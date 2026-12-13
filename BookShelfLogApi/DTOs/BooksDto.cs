namespace BookShelfLogApi.DTOs;

public record CreateBookDto(
    string Title,
    string Author,
    int TotalPages,
    string? Status
);

public record UpdateBookDto(
    string Title,
    string Author,
    int TotalPages,
    int PagesRead,
    string Status
);

public record BookResponseDto(
    int Id,
    string Title,
    string Author,
    int TotalPages,
    int PagesRead,
    string Status,
    DateTime CreatedAt
);