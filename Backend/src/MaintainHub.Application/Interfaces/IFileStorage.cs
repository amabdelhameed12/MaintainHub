namespace MaintainHub.Application.Interfaces;

public record StoredFile(string StoragePath, string FileName, long SizeBytes, string ContentType);

public interface IFileStorage
{
    Task<StoredFile> SaveAsync(Stream content, string fileName, string contentType, string subFolder, CancellationToken ct = default);
    string GetPublicUrl(string storagePath);
    void Delete(string storagePath);
}
