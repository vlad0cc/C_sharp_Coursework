using Microsoft.AspNetCore.Http;
using SimpleEDMS.dto.request;
using SimpleEDMS.model;

namespace SimpleEDMS.interfaces;

public interface IDocumentService
{
    Task<Document> CreateAsync(Guid authorId, CreateDocumentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Document>> GetMyDocumentsAsync(Guid authorId, CancellationToken cancellationToken = default);
    Task<Document?> GetByIdAsync(Guid requesterId, Guid documentId, CancellationToken cancellationToken = default);
    Task<Document?> UpdateAsync(Guid requesterId, Guid documentId, UpdateDocumentRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid requesterId, Guid documentId, CancellationToken cancellationToken = default);
    Task<Document?> AttachAsync(Guid requesterId, Guid documentId, IFormFile file, CancellationToken cancellationToken = default);
    Task<Document?> SendAsync(Guid requesterId, Guid documentId, SendDocumentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Document>> GetInboxAsync(Guid workerId, CancellationToken cancellationToken = default);
    Task<Document?> SignAsync(Guid workerId, Guid documentId, SignDocumentRequest request, CancellationToken cancellationToken = default);
    Task<Document?> RejectAsync(Guid workerId, Guid documentId, RejectDocumentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DocumentFlow>> GetHistoryAsync(Guid requesterId, Guid documentId, CancellationToken cancellationToken = default);
}
