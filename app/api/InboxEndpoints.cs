using System.Security.Claims;
using SimpleEDMS.dto;
using SimpleEDMS.dto.response;
using SimpleEDMS.interfaces;
using SimpleEDMS.model;

namespace SimpleEDMS.api;

public static class InboxEndpoints
{
    public static RouteGroupBuilder MapInboxEndpoints(this RouteGroupBuilder root)
    {
        root.MapGet("/inbox", async (
                ClaimsPrincipal user,
                IDocumentService documents,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                var workerId = user.GetRequiredWorkerId();
                var result = await documents.GetInboxAsync(workerId, cancellationToken);

                return Results.Ok(result.Select(document =>
                {
                    var activeStep = document.FlowSteps
                        .OrderBy(x => x.Step)
                        .First(x => x.AssigneeId == workerId && x.Status == DocumentFlowStatus.Active);

                    return mapper.MapInbox(document, activeStep);
                }));
            })
            .WithTags("Inbox")
            .WithSummary("Документы, ожидающие моей подписи")
            .Produces<IEnumerable<InboxDocumentResponse>>(StatusCodes.Status200OK);

        return root;
    }
}
