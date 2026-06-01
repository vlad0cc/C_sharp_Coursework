using Microsoft.Extensions.Options;
using SimpleEDMS.interfaces;
using SimpleEDMS.model;

namespace SimpleEDMS.services;

public class FileStorageService(IOptions<StorageOptions> storageOptions, IHostEnvironment environment)
    : IFileStorageService
{
    public async Task<string> SaveAttachmentAsync(
        Guid documentId,
        IFormFile file,
        string? currentAttachmentPath,
        CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
        {
            throw new ArgumentException("Файл вложения пустой.");
        }

        var storageRoot = ResolveStorageRoot();
        Directory.CreateDirectory(storageRoot);

        var documentDirectory = Path.Combine(storageRoot, documentId.ToString());
        Directory.CreateDirectory(documentDirectory);

        var originalFileName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(originalFileName))
        {
            throw new ArgumentException("У вложения должно быть имя файла.");
        }

        var storedFileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{originalFileName}";
        var fullPath = Path.Combine(documentDirectory, storedFileName);

        await using (var stream = File.Create(fullPath))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        DeleteExistingFile(storageRoot, currentAttachmentPath);

        return Path.Combine(storageOptions.Value.RootPath, documentId.ToString(), storedFileName)
            .Replace("\\", "/");
    }

    private string ResolveStorageRoot()
    {
        var rootPath = storageOptions.Value.RootPath;
        return Path.IsPathRooted(rootPath)
            ? rootPath
            : Path.Combine(environment.ContentRootPath, rootPath);
    }

    private static void DeleteExistingFile(string storageRoot, string? currentAttachmentPath)
    {
        if (string.IsNullOrWhiteSpace(currentAttachmentPath))
        {
            return;
        }

        var relativePath = currentAttachmentPath.Replace("/", Path.DirectorySeparatorChar.ToString());
        var segments = relativePath.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length < 2)
        {
            return;
        }

        var pathWithoutRootSegment = Path.Combine(segments.Skip(1).ToArray());
        var existingFullPath = Path.Combine(storageRoot, pathWithoutRootSegment);
        if (File.Exists(existingFullPath))
        {
            File.Delete(existingFullPath);
        }
    }
}
