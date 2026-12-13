
namespace BookShelfLogApi.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int TotalPages { get; set; }
    public int PagesRead { get; set; }
    public string Status { get; set; } = "Unread";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ReadingSession> ReadingSessions { get; set; } = [];
}