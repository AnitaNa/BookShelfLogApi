namespace BookShelfLogApi.Models;

public class ReadingSession
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int PagesLogged { get; set; }
    public string? Notes { get; set; }
    public DateTime LoggedAt { get; set; } = DateTime.UtcNow;

    public Book? Book { get; set; }
}