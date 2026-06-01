using Microsoft.EntityFrameworkCore;
using SimpleEDMS.database;
using SimpleEDMS.dto.request;
using SimpleEDMS.interfaces;
using SimpleEDMS.model;

namespace SimpleEDMS.services;

public class DocumentService(
    EdmsDbContext db,
    IFileStorageService fileStorageService,
    TimeProvider timeProvider) : IDocumentService
{
    public async Task<Document> CreateAsync(
        Guid authorId,
        CreateDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateDocument(request.Title, request.Content);
        await EnsureActiveWorkerAsync(authorId, cancellationToken);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var document = new Document
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            Type = request.Type,
            Status = DocumentStatus.Draft,
            AuthorId = authorId,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Documents.Add(document);
        AddAuditLog(authorId, "DocumentCreated", document.Id, $"Создан документ \"{document.Title}\".");
        await db.SaveChangesAsync(cancellationToken);

        return await GetOwnedDocumentOrThrowAsync(document.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<Document>> GetMyDocumentsAsync(
        Guid authorId,
        CancellationToken cancellationToken = default)
        => await DetailedDocuments()
            .AsNoTracking()
            .Where(x => x.AuthorId == authorId)
            .OrderByDescending(x => x.UpdatedAt)
            .ToListAsync(cancellationToken);

    public async Task<Document?> GetByIdAsync(
        Guid requesterId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var document = await DetailedDocuments()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);

        if (document is null || !CanAccessDocument(document, requesterId))
        {
            return null;
        }

        return document;
    }

    public async Task<Document?> UpdateAsync(
        Guid requesterId,
        Guid documentId,
        UpdateDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateDocument(request.Title, request.Content);

        var document = await DetailedDocuments()
            .FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
        {
            return null;
        }

        EnsureAuthorCanModifyDraft(document, requesterId);

        document.Title = request.Title.Trim();
        document.Content = request.Content.Trim();
        document.Type = request.Type;
        document.UpdatedAt = timeProvider.GetUtcNow().UtcDateTime;

        AddAuditLog(requesterId, "DocumentUpdated", document.Id, $"Обновлен документ \"{document.Title}\".");
        await db.SaveChangesAsync(cancellationToken);

        return await GetOwnedDocumentOrThrowAsync(documentId, cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid requesterId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var document = await db.Documents
            .Include(x => x.FlowSteps)
            .FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
        {
            return false;
        }

        EnsureAuthorCanModifyDraft(document, requesterId);

        db.Documents.Remove(document);
        AddAuditLog(requesterId, "DocumentDeleted", documentId, $"Удален документ \"{document.Title}\".");
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<Document?> AttachAsync(
        Guid requesterId,
        Guid documentId,
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        var document = await DetailedDocuments()
            .FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
        {
            return null;
        }

        EnsureAuthorCanModifyDraft(document, requesterId);

        document.AttachmentPath = await fileStorageService.SaveAttachmentAsync(
            document.Id,
            file,
            document.AttachmentPath,
            cancellationToken);
        document.UpdatedAt = timeProvider.GetUtcNow().UtcDateTime;

        AddAuditLog(
            requesterId,
            "DocumentAttachmentUpdated",
            document.Id,
            $"Прикреплен файл {file.FileName}.");
        await db.SaveChangesAsync(cancellationToken);

        return await GetOwnedDocumentOrThrowAsync(documentId, cancellationToken);
    }

    public async Task<Document?> SendAsync(
        Guid requesterId,
        Guid documentId,
        SendDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        var document = await DetailedDocuments()
            .FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
        {
            return null;
        }

        EnsureAuthorCanModifyDraft(document, requesterId);

        if (request.TargetWorkerId == requesterId)
        {
            throw new ArgumentException("Нельзя отправить документ самому себе.");
        }

        var author = await EnsureActiveWorkerAsync(requesterId, cancellationToken);
        var target = await EnsureActiveWorkerAsync(request.TargetWorkerId, cancellationToken);
        var route = await BuildApprovalRouteAsync(author, target, cancellationToken);

        db.DocumentFlows.RemoveRange(document.FlowSteps);
        document.FlowSteps.Clear();

        for (var i = 0; i < route.Count; i++)
        {
            var assignee = route[i];
            var flow = new DocumentFlow
            {
                Id = Guid.NewGuid(),
                DocumentId = document.Id,
                AssigneeId = assignee.Id,
                Step = i + 1,
                Status = i == 0 ? DocumentFlowStatus.Active : DocumentFlowStatus.Waiting
            };

            document.FlowSteps.Add(flow);
        }

        document.Status = DocumentStatus.InProgress;
        document.UpdatedAt = timeProvider.GetUtcNow().UtcDateTime;

        var routeDetails = string.Join(" -> ", route.Select(x => $"{x.FullName} ({x.Position})"));
        var sendComment = string.IsNullOrWhiteSpace(request.Comment)
            ? string.Empty
            : $" Комментарий отправителя: {request.Comment.Trim()}";
        AddAuditLog(
            requesterId,
            "DocumentSent",
            document.Id,
            $"Документ отправлен на согласование: {routeDetails}.{sendComment}");

        await db.SaveChangesAsync(cancellationToken);
        return await GetOwnedDocumentOrThrowAsync(documentId, cancellationToken);
    }

    public async Task<IReadOnlyList<Document>> GetInboxAsync(
        Guid workerId,
        CancellationToken cancellationToken = default)
        => await DetailedDocuments()
            .AsNoTracking()
            .Where(x => x.Status == DocumentStatus.InProgress
                && x.FlowSteps.Any(step => step.AssigneeId == workerId && step.Status == DocumentFlowStatus.Active))
            .OrderByDescending(x => x.UpdatedAt)
            .ToListAsync(cancellationToken);

    public async Task<Document?> SignAsync(
        Guid workerId,
        Guid documentId,
        SignDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        var document = await DetailedDocuments()
            .FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
        {
            return null;
        }

        EnsureInProgress(document);

        var activeStep = document.FlowSteps
            .OrderBy(x => x.Step)
            .FirstOrDefault(x => x.AssigneeId == workerId && x.Status == DocumentFlowStatus.Active);
        if (activeStep is null)
        {
            throw new UnauthorizedAccessException("У вас нет активного шага согласования по этому документу.");
        }

        activeStep.Status = DocumentFlowStatus.Signed;
        activeStep.Comment = NormalizeOptionalText(request.Comment);
        activeStep.SignedAt = timeProvider.GetUtcNow().UtcDateTime;
        document.UpdatedAt = activeStep.SignedAt.Value;

        var nextStep = document.FlowSteps
            .Where(x => x.Step > activeStep.Step && x.Status == DocumentFlowStatus.Waiting)
            .OrderBy(x => x.Step)
            .FirstOrDefault();

        if (nextStep is null)
        {
            document.Status = DocumentStatus.Completed;
            AddAuditLog(
                workerId,
                "DocumentCompleted",
                document.Id,
                $"Последний шаг подписан работником {activeStep.Assignee?.FullName ?? workerId.ToString()}.");
        }
        else
        {
            nextStep.Status = DocumentFlowStatus.Active;
            AddAuditLog(
                workerId,
                "DocumentSigned",
                document.Id,
                $"Подписан шаг {activeStep.Step}, активирован шаг {nextStep.Step}.");
        }

        await db.SaveChangesAsync(cancellationToken);
        return await GetOwnedDocumentOrThrowAsync(documentId, cancellationToken);
    }

    public async Task<Document?> RejectAsync(
        Guid workerId,
        Guid documentId,
        RejectDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Comment))
        {
            throw new ArgumentException("Причина отклонения обязательна.");
        }

        var document = await DetailedDocuments()
            .FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
        {
            return null;
        }

        EnsureInProgress(document);

        var activeStep = document.FlowSteps
            .OrderBy(x => x.Step)
            .FirstOrDefault(x => x.AssigneeId == workerId && x.Status == DocumentFlowStatus.Active);
        if (activeStep is null)
        {
            throw new UnauthorizedAccessException("У вас нет активного шага согласования по этому документу.");
        }

        activeStep.Status = DocumentFlowStatus.Rejected;
        activeStep.Comment = request.Comment.Trim();
        activeStep.SignedAt = timeProvider.GetUtcNow().UtcDateTime;
        document.Status = DocumentStatus.Rejected;
        document.UpdatedAt = activeStep.SignedAt.Value;

        AddAuditLog(
            workerId,
            "DocumentRejected",
            document.Id,
            $"Документ отклонен на шаге {activeStep.Step}: {activeStep.Comment}");

        await db.SaveChangesAsync(cancellationToken);
        return await GetOwnedDocumentOrThrowAsync(documentId, cancellationToken);
    }

    public async Task<IReadOnlyList<DocumentFlow>> GetHistoryAsync(
        Guid requesterId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var document = await GetByIdAsync(requesterId, documentId, cancellationToken);
        return document?.FlowSteps
            .OrderBy(x => x.Step)
            .ToArray() ?? [];
    }

    private IQueryable<Document> DetailedDocuments()
        => db.Documents
            .Include(x => x.Author)
            .Include(x => x.FlowSteps)
                .ThenInclude(x => x.Assignee);

    private static bool CanAccessDocument(Document document, Guid requesterId)
        => document.AuthorId == requesterId
            || document.FlowSteps.Any(x => x.AssigneeId == requesterId);

    private static void EnsureInProgress(Document document)
    {
        if (document.Status != DocumentStatus.InProgress)
        {
            throw new InvalidOperationException("Документ не находится в процессе согласования.");
        }
    }

    private static void ValidateDocument(string title, string content)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Поле Title обязательно.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Поле Content обязательно.");
        }
    }

    private void EnsureAuthorCanModifyDraft(Document document, Guid requesterId)
    {
        if (document.AuthorId != requesterId)
        {
            throw new UnauthorizedAccessException("Изменять документ может только автор.");
        }

        if (document.Status != DocumentStatus.Draft)
        {
            throw new InvalidOperationException("Изменять или удалять можно только документ в статусе Draft.");
        }
    }

    private async Task<Worker> EnsureActiveWorkerAsync(Guid workerId, CancellationToken cancellationToken)
    {
        var worker = await db.Workers
            .FirstOrDefaultAsync(x => x.Id == workerId, cancellationToken);
        if (worker is null)
        {
            throw new InvalidOperationException("Работник не найден.");
        }

        if (!worker.IsActive)
        {
            throw new InvalidOperationException("Работник деактивирован.");
        }

        return worker;
    }

    private async Task<List<Worker>> BuildApprovalRouteAsync(
        Worker author,
        Worker target,
        CancellationToken cancellationToken)
    {
        var chain = new List<Worker>();
        var current = author;

        while (current.ManagerId.HasValue)
        {
            var manager = await db.Workers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == current.ManagerId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Нарушена цепочка руководителей.");

            chain.Add(manager);
            if (manager.Id == target.Id)
            {
                return chain;
            }

            current = manager;
        }

        return [target];
    }

    private void AddAuditLog(Guid workerId, string action, Guid? documentId, string? details)
    {
        db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            WorkerId = workerId,
            DocumentId = documentId,
            Action = action,
            Timestamp = timeProvider.GetUtcNow().UtcDateTime,
            Details = details
        });
    }

    private async Task<Document> GetOwnedDocumentOrThrowAsync(Guid documentId, CancellationToken cancellationToken)
        => await DetailedDocuments()
            .AsNoTracking()
            .FirstAsync(x => x.Id == documentId, cancellationToken);

    private static string? NormalizeOptionalText(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
