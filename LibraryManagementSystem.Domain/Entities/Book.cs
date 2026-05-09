namespace LibraryManagementSystem.Domain.Entities;


public class Book
{
    public int Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Status { get; set; } = "Available";
    public bool IsReference { get; set; }
    public int Year { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public List<BookAuthor> BookAuthors { get; set; } = new();
}
