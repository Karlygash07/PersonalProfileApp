using Microsoft.AspNetCore.Http;

namespace PersonalProfileApp.Services;

public interface IImageUploadService
{
    Task<(bool IsValid, string? Error)> ValidateAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);

    Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);

    void Delete(string? relativePath);
}
