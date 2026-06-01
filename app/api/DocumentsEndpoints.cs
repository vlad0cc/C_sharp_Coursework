using System.Security.Claims;
using SimpleEDMS.dto;
using SimpleEDMS.dto.request;
using SimpleEDMS.dto.response;
using SimpleEDMS.interfaces;

namespace SimpleEDMS.api;

public static class DocumentsEndpoints
{
    public static RouteGroupBuilder MapDocumentsEndpoints(this RouteGroupBuilder root)
    {
        var group = root.MapGroup("/documents").WithTags("Documents");

        group.MapPost("/", async (
                CreateDocumentRequest request,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var created = await documents.CreateAsync(
                        user.GetRequiredWorkerId(),
                        request,
                        cancellationToken);
                    return Results.Created($"/documents/{created.Id}", mapper.MapDetails(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать документ")
            .Produces<DocumentDetailsResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapGet("/", async (
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                var result = await documents.GetMyDocumentsAsync(user.GetRequiredWorkerId(), cancellationToken);
                return Results.Ok(result.Select(mapper.MapSummary));
            })
            .WithSummary("Мои документы")
            .Produces<IEnumerable<DocumentSummaryResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{documentId:guid}", async (
                Guid documentId,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                var document = await documents.GetByIdAsync(user.GetRequiredWorkerId(), documentId, cancellationToken);
                return document is null
                    ? Results.NotFound(new ErrorResponse { Message = "Документ не найден." })
                    : Results.Ok(mapper.MapDetails(document));
            })
            .WithSummary("Просмотр документа")
            .Produces<DocumentDetailsResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPut("/{documentId:guid}", async (
                Guid documentId,
                UpdateDocumentRequest request,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var document = await documents.UpdateAsync(
                        user.GetRequiredWorkerId(),
                        documentId,
                        request,
                        cancellationToken);

                    return document is null
                        ? Results.NotFound(new ErrorResponse { Message = "Документ не найден." })
                        : Results.Ok(mapper.MapDetails(document));
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Results.Json(new ErrorResponse { Message = ex.Message }, statusCode: StatusCodes.Status403Forbidden);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Редактировать документ")
            .Produces<DocumentDetailsResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{documentId:guid}", async (
                Guid documentId,
                ClaimsPrincipal user,
                IDocumentService documents,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var deleted = await documents.DeleteAsync(
                        user.GetRequiredWorkerId(),
                        documentId,
                        cancellationToken);

                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Документ не найден." });
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Results.Json(new ErrorResponse { Message = ex.Message }, statusCode: StatusCodes.Status403Forbidden);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить документ")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{documentId:guid}/attach", async (
                Guid documentId,
                IFormFile file,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var document = await documents.AttachAsync(
                        user.GetRequiredWorkerId(),
                        documentId,
                        file,
                        cancellationToken);

                    return document is null
                        ? Results.NotFound(new ErrorResponse { Message = "Документ не найден." })
                        : Results.Ok(mapper.MapDetails(document));
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Results.Json(new ErrorResponse { Message = ex.Message }, statusCode: StatusCodes.Status403Forbidden);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .Accepts<IFormFile>("multipart/form-data")
            .WithSummary("Прикрепить файл")
            .Produces<DocumentDetailsResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{documentId:guid}/send", async (
                Guid documentId,
                SendDocumentRequest request,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var document = await documents.SendAsync(
                        user.GetRequiredWorkerId(),
                        documentId,
                        request,
                        cancellationToken);

                    return document is null
                        ? Results.NotFound(new ErrorResponse { Message = "Документ не найден." })
                        : Results.Ok(mapper.MapDetails(document));
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Results.Json(new ErrorResponse { Message = ex.Message }, statusCode: StatusCodes.Status403Forbidden);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Отправить на согласование")
            .Produces<DocumentDetailsResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{documentId:guid}/sign", async (
                Guid documentId,
                SignDocumentRequest request,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var document = await documents.SignAsync(
                        user.GetRequiredWorkerId(),
                        documentId,
                        request,
                        cancellationToken);

                    return document is null
                        ? Results.NotFound(new ErrorResponse { Message = "Документ не найден." })
                        : Results.Ok(mapper.MapDetails(document));
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Results.Json(new ErrorResponse { Message = ex.Message }, statusCode: StatusCodes.Status403Forbidden);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Подписать документ")
            .Produces<DocumentDetailsResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{documentId:guid}/reject", async (
                Guid documentId,
                RejectDocumentRequest request,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var document = await documents.RejectAsync(
                        user.GetRequiredWorkerId(),
                        documentId,
                        request,
                        cancellationToken);

                    return document is null
                        ? Results.NotFound(new ErrorResponse { Message = "Документ не найден." })
                        : Results.Ok(mapper.MapDetails(document));
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Results.Json(new ErrorResponse { Message = ex.Message }, statusCode: StatusCodes.Status403Forbidden);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Отклонить документ")
            .Produces<DocumentDetailsResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{documentId:guid}/history", async (
                Guid documentId,
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                var workerId = user.GetRequiredWorkerId();
                var document = await documents.GetByIdAsync(workerId, documentId, cancellationToken);
                if (document is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Документ не найден." });
                }

                var flows = await documents.GetHistoryAsync(workerId, documentId, cancellationToken);
                return Results.Ok(flows.Select(mapper.Map));
            })
            .WithSummary("История согласования")
            .Produces<IEnumerable<DocumentFlowResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return root;
    }
}
