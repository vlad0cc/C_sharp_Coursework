using Microsoft.EntityFrameworkCore;
using SimpleEDMS.database;
using SimpleEDMS.interfaces;
using SimpleEDMS.model;

namespace SimpleEDMS.services;

public class AuditService(EdmsDbContext db) : IAuditService
{
    public async Task<IReadOnlyList<AuditLog>> GetAsync(
        Guid? workerId,
        Guid? documentId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        if (from.HasValue && to.HasValue && from > to)
        {
            throw new ArgumentException("Параметр from не может быть больше to.");
        }

        var query = db.AuditLogs
            .AsNoTracking()
            .Include(x => x.Worker)
            .AsQueryable();

        if (workerId.HasValue)
        {
            query = query.Where(x => x.WorkerId == workerId.Value);
        }

        if (documentId.HasValue)
        {
            query = query.Where(x => x.DocumentId == documentId.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(x => x.Timestamp >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(x => x.Timestamp <= to.Value);
        }

        return await query
            .OrderByDescending(x => x.Timestamp)
            .ToListAsync(cancellationToken);
    }
}
