using MaintainHub.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace MaintainHub.Infrastructure.FileStorage;

public class LocalFileStorage : IFileStorage
{
    private readonly LocalFileStorageOptions _options;

    public LocalFileStorage(IOptions<LocalFileStorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<StoredFile> SaveAsync(Stream content, string fileName, string contentType, string subFolder, CancellationToken ct = default)
    {
        var safeName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var folder = Path.Combine(_options.RootPath, subFolder);
        Directory.CreateDirectory(folder);

        var fullPath = Path.Combine(folder, safeName);
        await using (var fileStream = File.Create(fullPath))
        {
            await content.CopyToAsync(fileStream, ct);
        }

        var relativePath = Path.Combine(subFolder, safeName).Replace('\\', '/');
        var size = new FileInfo(fullPath).Length;

        return new StoredFile(relativePath, fileName, size, contentType);
    }

    public string GetPublicUrl(string storagePath) => $"{_options.PublicBaseUrl.TrimEnd('/')}/{storagePath.TrimStart('/')}";

    public void Delete(string storagePath)
    {
        var fullPath = Path.Combine(_options.RootPath, storagePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
