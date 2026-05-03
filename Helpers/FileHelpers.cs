using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;

public static class FileHelpers
{
    public static string SaveFile(IFormFile file)
    {
        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine("Uploads", fileName);

        Directory.CreateDirectory("Uploads");

        using var stream = new FileStream(filePath, FileMode.Create);
        file.CopyTo(stream);

        return filePath;
    }
}