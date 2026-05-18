namespace CyberTask.API.Models;

public class Attachment
{
    public int Id { get; set; }
    public int CardId { get; set; }
    public int UploadedById { get; set; }
    public string FileName { get; set; } = "";
    public string FilePath { get; set; } = "";
    public long FileSize { get; set; }
    public string MimeType { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Card Card { get; set; } = null!;
    public User UploadedBy { get; set; } = null!;
}
