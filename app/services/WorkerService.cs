using Microsoft.EntityFrameworkCore;
using SimpleEDMS.database;
using SimpleEDMS.interfaces;
using SimpleEDMS.model;

namespace SimpleEDMS.services;

public class WorkerService(EdmsDbContext db) : IWorkerService
{
    public async Task<IReadOnlyList<Worker>> GetAllAsync(CancellationToken cancellationToken = default)
        => await db.Workers
            .AsNoTracking()
            .OrderBy(x => x.Department)
            .ThenByDescending(x => x.Position)
            .ThenBy(x => x.FullName)
            .ToListAsync(cancellationToken);

    public async Task<Worker?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await db.Workers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Worker>> GetChainAsync(Guid workerId, CancellationToken cancellationToken = default)
    {
        var worker = await db.Workers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == workerId, cancellationToken);

        if (worker is null)
        {
            return [];
        }

        var chain = new List<Worker> { worker };
        var currentManagerId = worker.ManagerId;

        while (currentManagerId.HasValue)
        {
            var manager = await db.Workers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == currentManagerId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Нарушена целостность иерархии работников.");

            chain.Add(manager);
            currentManagerId = manager.ManagerId;
        }

        return chain;
    }
}
