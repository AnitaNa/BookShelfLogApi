namespace BookShelfLogApi.DTOs;

public record CreateReadingSessionDto(
    int BookId,
    int PagesLogged,
    string? Notes
);

public record ReadingSessionResponseDto(
    int Id,
    int BookId,
    int PagesLogged,
    string? Notes,
    DateTime LoggedAt
);