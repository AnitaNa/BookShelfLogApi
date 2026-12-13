using BookShelfLogApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookShelfLogApi.Data;

public class BookShelfDbContext : DbContext
{
    public BookShelfDbContext(DbContextOptions<BookShelfDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<ReadingSession> ReadingSessions => Set<ReadingSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Author).IsRequired().HasMaxLength(150);
            entity.Property(b => b.Status).IsRequired().HasMaxLength(50);

            entity.HasMany(b => b.ReadingSessions)
                  .WithOne(rs => rs.Book)
                  .HasForeignKey(rs => rs.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReadingSession>(entity =>
        {
            entity.ToTable("ReadingSessions");
            entity.HasKey(rs => rs.Id);
            entity.Property(rs => rs.Notes).HasMaxLength(1000);
        });
    }
}