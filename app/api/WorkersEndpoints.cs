using SimpleEDMS.dto;
using SimpleEDMS.dto.response;
using SimpleEDMS.interfaces;

namespace SimpleEDMS.api;

public static class WorkersEndpoints
{
    public static RouteGroupBuilder MapWorkersEndpoints(this RouteGroupBuilder root)
    {
        var group = root.MapGroup("/workers").WithTags("Workers");

        group.MapGet("/", async (IWorkerService workers, IMapper mapper, CancellationToken cancellationToken) =>
            {
                var result = await workers.GetAllAsync(cancellationToken);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Список работников")
            .Produces<IEnumerable<WorkerResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{workerId:guid}", async (
                Guid workerId,
                IWorkerService workers,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                var worker = await workers.GetByIdAsync(workerId, cancellationToken);
                return worker is null
                    ? Results.NotFound(new ErrorResponse { Message = "Работник не найден." })
                    : Results.Ok(mapper.Map(worker));
            })
            .WithSummary("Карточка работника")
            .Produces<WorkerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{workerId:guid}/chain", async (
                Guid workerId,
                IWorkerService workers,
                IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                var worker = await workers.GetByIdAsync(workerId, cancellationToken);
                if (worker is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Работник не найден." });
                }

                var chain = await workers.GetChainAsync(workerId, cancellationToken);
                return Results.Ok(new WorkerChainResponse
                {
                    WorkerId = workerId,
                    Chain = chain.Select(mapper.Map).ToArray()
                });
            })
            .WithSummary("Цепочка работника до вершины")
            .Produces<WorkerChainResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return root;
    }
}
