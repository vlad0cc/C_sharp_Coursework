using SimpleEDMS.dto.response;
using SimpleEDMS.model;

namespace SimpleEDMS.dto;

public class Mapper : IMapper
{
    public WorkerResponse Map(Worker worker) => new()
    {
        Id = worker.Id,
        FullName = worker.FullName,
        Email = worker.Email,
        Position = worker.Position,
        Department = worker.Department,
        ManagerId = worker.ManagerId,
        CreatedAt = worker.CreatedAt,
        IsActive = worker.IsActive
    };

    public AuthResponse Map(Worker worker, AuthToken token) => new()
    {
        AccessToken = token.AccessToken,
        ExpiresAt = token.ExpiresAt,
        Worker = Map(worker)
    };

    public DocumentSummaryResponse MapSummary(Document document) => new()
    {
        Id = document.Id,
        Title = document.Title,
        Type = document.Type,
        Status = document.Status,
        AuthorId = document.AuthorId,
        AuthorName = document.Author?.FullName ?? string.Empty,
        CreatedAt = document.CreatedAt,
        UpdatedAt = document.UpdatedAt,
        AttachmentPath = document.AttachmentPath
    };

    public DocumentDetailsResponse MapDetails(Document document) => new()
    {
        Id = document.Id,
        Title = document.Title,
        Content = document.Content,
        Type = document.Type,
        Status = document.Status,
        AuthorId = document.AuthorId,
        AuthorName = document.Author?.FullName ?? string.Empty,
        CreatedAt = document.CreatedAt,
        UpdatedAt = document.UpdatedAt,
        AttachmentPath = document.AttachmentPath,
        FlowHistory = document.FlowSteps
            .OrderBy(x => x.Step)
            .Select(Map)
            .ToArray()
    };

    public DocumentFlowResponse Map(DocumentFlow flow) => new()
    {
        Id = flow.Id,
        DocumentId = flow.DocumentId,
        AssigneeId = flow.AssigneeId,
        AssigneeName = flow.Assignee?.FullName ?? string.Empty,
        AssigneePosition = flow.Assignee?.Position ?? WorkerPosition.Junior,
        Step = flow.Step,
        Status = flow.Status,
        Comment = flow.Comment,
        SignedAt = flow.SignedAt
    };

    public InboxDocumentResponse MapInbox(Document document, DocumentFlow activeFlow) => new()
    {
        Id = document.Id,
        Title = document.Title,
        Type = document.Type,
        Status = document.Status,
        AuthorId = document.AuthorId,
        AuthorName = document.Author?.FullName ?? string.Empty,
        CreatedAt = document.CreatedAt,
        UpdatedAt = document.UpdatedAt,
        AttachmentPath = document.AttachmentPath,
        CurrentStep = activeFlow.Step
    };

    public AuditLogResponse Map(AuditLog log) => new()
    {
        Id = log.Id,
        WorkerId = log.WorkerId,
        WorkerName = log.Worker?.FullName ?? string.Empty,
        DocumentId = log.DocumentId,
        Action = log.Action,
        Timestamp = log.Timestamp,
        Details = log.Details
    };
}
