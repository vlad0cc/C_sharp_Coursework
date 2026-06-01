using Microsoft.AspNetCore.Http;

namespace SimpleEDMS.interfaces;

public interface IFileStorageService
{
    Task<string> SaveAttachmentAsync(
        Guid documentId,
        IFormFile file,
        string? currentAttachmentPath,
        CancellationToken cancellationToken = default);
}
