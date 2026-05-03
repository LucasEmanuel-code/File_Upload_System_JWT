public class FileRecord
{
    public int Id { get; set; }
    public string? FileName { get; set; }
    public string? Type { get; set; }
    public string? Path { get; set; }
    public long Size { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }
}