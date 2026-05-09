using LibraryManagementSystem.Services.Events;
using LibraryManagementSystem.Services.Services;

namespace LibraryManagementSystem.Services.Services;

public class NotificationService
{
    public void Subscribe(BookCheckoutService checkoutService)
    {
        checkoutService.OnBookCheckedOut += OnBookCheckedOutHandler;
    }

    public void Unsubscribe(BookCheckoutService checkoutService)
    {
        checkoutService.OnBookCheckedOut -= OnBookCheckedOutHandler;
    }

    private void OnBookCheckedOutHandler(object? sender, BookCheckedOutEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine(
            $"[NotificationService] Book {e.BookId} checked out at {e.CheckedOutAt:O}");
    }
}
