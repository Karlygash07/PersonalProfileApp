using Microsoft.AspNetCore.Http;

namespace PersonalProfileApp.Services;

public sealed class ImageUploadService(IWebHostEnvironment environment) : IImageUploadService
{
    private const long MaximumFileSize = 2 * 1024 * 1024;
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47];

    public async Task<(bool IsValid, string? Error)> ValidateAsync(
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (file.Length == 0)
        {
            return (false, "Сурет файлы бос болмауы керек.");
        }

        if (file.Length > MaximumFileSize)
        {
            return (false, "Сурет өлшемі 2 MB-тан аспауы керек.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png"))
        {
            return (false, "Тек .jpg, .jpeg және .png файлдарына рұқсат етіледі.");
        }

        var contentType = file.ContentType.ToLowerInvariant();
        var expectedContentType = extension == ".png" ? "image/png" : "image/jpeg";
        if (contentType != expectedContentType)
        {
            return (false, "Файлдың MIME түрі кеңейтіміне сәйкес келмейді.");
        }

        var signature = extension == ".png" ? PngSignature : JpegSignature;
        if (file.Length < signature.Length)
        {
            return (false, "Файлдың мазмұны жарамды JPEG немесе PNG суреті емес.");
        }

        var header = new byte[signature.Length];
        await using var stream = file.OpenReadStream();
        await stream.ReadExactlyAsync(header, cancellationToken);

        if (!header.AsSpan().SequenceEqual(signature))
        {
            return (false, "Файлдың мазмұны жарамды JPEG немесе PNG суреті емес.");
        }

        return (true, null);
    }

    public async Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png"))
        {
            throw new InvalidOperationException("Сақтау алдында суреттің кеңейтімін тексеру қажет.");
        }

        var uploadsDirectory = Path.Combine(environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDirectory);

        var fileName = Guid.NewGuid().ToString("N") + extension;
        var destinationPath = Path.Combine(uploadsDirectory, fileName);
        var completed = false;

        try
        {
            await using var destination = new FileStream(
                destinationPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);
            await using var source = file.OpenReadStream();
            await source.CopyToAsync(destination, cancellationToken);
            completed = true;
            return "/uploads/" + fileName;
        }
        finally
        {
            if (!completed && File.Exists(destinationPath))
            {
                File.Delete(destinationPath);
            }
        }
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var fileName = Path.GetFileName(relativePath);
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
        if (extension is not (".jpg" or ".jpeg" or ".png")
            || !Guid.TryParseExact(nameWithoutExtension, "N", out _))
        {
            return;
        }

        var uploadsDirectory = Path.GetFullPath(Path.Combine(environment.WebRootPath, "uploads"));
        var filePath = Path.GetFullPath(Path.Combine(uploadsDirectory, fileName));
        var uploadsPrefix = uploadsDirectory + Path.DirectorySeparatorChar;
        if (filePath.StartsWith(uploadsPrefix, StringComparison.OrdinalIgnoreCase) && File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
