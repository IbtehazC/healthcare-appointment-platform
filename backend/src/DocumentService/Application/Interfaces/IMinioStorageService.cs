namespace DocumentService.Application.Interfaces;

public interface IMinioStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task<Stream> DownloadFileAsync(string objectName, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string objectName, CancellationToken cancellationToken = default);
}
