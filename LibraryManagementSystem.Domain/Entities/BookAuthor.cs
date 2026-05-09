namespace LibraryManagementSystem.Domain.Entities;

/// <summary>
/// Explicit join entity for the Many-to-Many relationship between Book and Author.
/// </summary>
public class BookAuthor
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
