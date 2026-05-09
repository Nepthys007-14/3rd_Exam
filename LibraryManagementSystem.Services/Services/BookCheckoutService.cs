using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;
using LibraryManagementSystem.Services.Events;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Services;

public delegate void BookCheckedOutEventHandler(object sender, BookCheckedOutEventArgs e);

public class BookCheckoutService
{
    private readonly LibraryDbContext _context;
    private readonly SemaphoreSlim _checkoutSemaphore = new(1, 1);

    public event BookCheckedOutEventHandler? OnBookCheckedOut;

    public BookCheckoutService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Book?> GetBookForCheckoutAsync(int bookId)
    {
        return await _context.Books
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == bookId);
    }

    public async Task CheckoutBookAsync(int bookId)
    {
        await _checkoutSemaphore.WaitAsync();
        try
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                throw new InvalidOperationException($"Book {bookId} not found.");

            if (book.IsReference)
                throw new InvalidOperationException($"Book '{book.Title}' is a reference book and cannot be checked out.");

            if (book.Quantity <= 0)
                throw new InvalidOperationException($"Book '{book.Title}' is out of stock.");

            book.Quantity--;
            book.Status = book.Quantity == 0 ? "Out of Stock" : "Available";
            await _context.SaveChangesAsync();

            OnBookCheckedOut?.Invoke(this, new BookCheckedOutEventArgs
            {
                BookId = bookId,
                CheckedOutAt = DateTime.UtcNow
            });
        }
        finally
        {
            _checkoutSemaphore.Release();
        }

        _ = Task.Run(async () => await SendEmailNotificationAsync(bookId));

        await LogTransactionAsync(bookId);
    }

    private async Task SendEmailNotificationAsync(int bookId)
    {
        //================= 3-second email send =======================
        await Task.Delay(3000);
    }

    private async Task LogTransactionAsync(int bookId)
    {
        var logPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LibraryManagementSystem",
            "checkout.log");

        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

        var entry = $"[{DateTime.UtcNow:O}] Book {bookId} checked out.{Environment.NewLine}";
        await File.AppendAllTextAsync(logPath, entry);
    }
}
