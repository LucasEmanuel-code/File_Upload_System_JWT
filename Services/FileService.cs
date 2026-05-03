using Microsoft.AspNetCore.Http;
using System;
using System.IO;

public class FileService : IFileService
{
    private readonly AppDbContext _context;

    public FileService(AppDbContext context)
    {
        _context = context;
    }

    public void Upload(IFormFile file, int userId)
    {
        // Lógica para salvar o arquivo no servidor e associá-lo ao usuário
        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        var path = Path.Combine("wwwroot/uploads", fileName);

        Directory.CreateDirectory("wwwroot/uploads");

        using (var stream = new FileStream(path, FileMode.Create))
        {
            file.CopyTo(stream);
        }

        var entity = new FileRecord
        {
            FileName = file.FileName,
            Path = path,
            Type = file.ContentType,
            Size = file.Length,
            UserId = userId
        };

        _context.Files.Add(entity);
        _context.SaveChanges();
    }
}