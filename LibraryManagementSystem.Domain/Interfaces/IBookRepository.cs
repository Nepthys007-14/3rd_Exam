using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Domain.Interfaces;

public interface IBookRepository
{
    Task<List<Book>> GetBooksByAuthorAsync(int authorId);
    Task<List<Book>> GetAllBooksAsync();
    Task<List<Book>> SearchBooksAsync(string searchTerm);
    Task<Book?> GetBookByIdAsync(int id);
    Task AddBookAsync(Book book);
    Task SaveChangesAsync();
}
