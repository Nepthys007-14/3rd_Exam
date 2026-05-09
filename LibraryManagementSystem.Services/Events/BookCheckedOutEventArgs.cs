namespace LibraryManagementSystem.Services.Events;

public class BookCheckedOutEventArgs : EventArgs
{
    public int BookId { get; set; }
    public DateTime CheckedOutAt { get; set; }
}
