using SimpleEDMS.dto;
using SimpleEDMS.dto.response;
using SimpleEDMS.interfaces;

namespace SimpleEDMS.api;

public static class AuditEndpoints
{
    public static RouteGroupBuilder MapAuditEndpoints(this RouteGroupBuilder root)
    {
        root.MapGet("/audit", async (
                Guid? workerId,
                Guid? documentId,
                DateTime? from,
                DateTime? to,
                IAuditService auditService,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var logs = await auditService.GetAsync(workerId, documentId, from, to, cancellationToken);
                    return Results.Ok(logs.Select(mapper.Map));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithTags("Audit")
            .WithSummary("Журнал действий")
            .Produces<IEnumerable<AuditLogResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        return root;
    }
}
