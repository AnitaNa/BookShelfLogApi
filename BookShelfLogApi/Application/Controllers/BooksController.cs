using BookShelfLogApi.DTOs;
using BookShelfLogApi.Models;
using BookShelfLogApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BookShelfLogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _bookRepository;

    public BooksController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await _bookRepository.GetAllAsync(cancellationToken);
        var response = books.Select(ToResponseDto).ToList();
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            return NotFound();
        }

        return Ok(ToResponseDto(book));
    }

    [HttpPost]
    public async Task<ActionResult<BookResponseDto>> Create(
        CreateBookDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Author))
        {
            return BadRequest("Title and Author are required.");
        }

        if (dto.TotalPages <= 0)
        {
            return BadRequest("TotalPages must be greater than 0.");
        }

        var book = new Book
        {
            Title = dto.Title.Trim(),
            Author = dto.Author.Trim(),
            TotalPages = dto.TotalPages,
            PagesRead = 0,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "Unread" : dto.Status.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var created = await _bookRepository.AddAsync(book, cancellationToken);
        var response = ToResponseDto(created);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateBookDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Author))
        {
            return BadRequest("Title and Author are required.");
        }

        if (dto.TotalPages <= 0)
        {
            return BadRequest("TotalPages must be greater than 0.");
        }

        if (dto.PagesRead < 0 || dto.PagesRead > dto.TotalPages)
        {
            return BadRequest("PagesRead must be between 0 and TotalPages.");
        }

        var existing = await _bookRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Title = dto.Title.Trim();
        existing.Author = dto.Author.Trim();
        existing.TotalPages = dto.TotalPages;
        existing.PagesRead = dto.PagesRead;
        existing.Status = string.IsNullOrWhiteSpace(dto.Status) ? existing.Status : dto.Status.Trim();

        await _bookRepository.UpdateAsync(existing, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _bookRepository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    private static BookResponseDto ToResponseDto(Book book) =>
        new(
            book.Id,
            book.Title,
            book.Author,
            book.TotalPages,
            book.PagesRead,
            book.Status,
            book.CreatedAt
        );
}