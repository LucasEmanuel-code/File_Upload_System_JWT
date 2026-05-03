using Microsoft.AspNetCore.Http;

public interface IFileService
{
    void Upload(IFormFile file, int userId);
}