using CyberTask.API.Data;
using CyberTask.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Services;

public class FileService(AppDbContext db, IConfiguration config, IWebHostEnvironment env)
{
    private static readonly HashSet<string> AllowedMimes =
    [
        "image/jpeg", "image/png", "image/gif", "image/webp",
        "application/pdf",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/zip", "text/plain"
    ];

    public async Task<Attachment> SaveAsync(int cardId, IFormFile file, int uploadedById)
    {
        var maxSize = config.GetValue<long>("FileStorage:MaxFileSizeBytes");
        if (file.Length > maxSize)
            throw new InvalidOperationException($"File exceeds {maxSize / 1024 / 1024} MB limit.");

        if (!AllowedMimes.Contains(file.ContentType))
            throw new InvalidOperationException("File type not allowed.");

        var boardId = await db.Cards.Where(c => c.Id == cardId)
            .Select(c => c.Column.BoardId).FirstOrDefaultAsync();

        var dir = Path.Combine(env.WebRootPath, "attachments", boardId.ToString(), cardId.ToString());
        Directory.CreateDirectory(dir);

        var fileName = $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
        var filePath = Path.Combine(dir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var attachment = new Attachment
        {
            CardId = cardId, UploadedById = uploadedById,
            FileName = file.FileName,
            FilePath = Path.Combine("attachments", boardId.ToString(), cardId.ToString(), fileName),
            FileSize = file.Length, MimeType = file.ContentType
        };
        db.Attachments.Add(attachment);
        await db.SaveChangesAsync();
        return attachment;
    }
}
