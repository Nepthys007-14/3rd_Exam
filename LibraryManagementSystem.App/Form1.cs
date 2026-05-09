using System.ComponentModel;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Strategies;
using LibraryManagementSystem.Infrastructure.Data;
using LibraryManagementSystem.Infrastructure.Repositories;
using LibraryManagementSystem.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.App
{
    public partial class Form1 : Form
    {
        private readonly LibraryDbContext _context;
        private readonly IBookRepository _bookRepository;
        private readonly BookCheckoutService _checkoutService;
        private readonly NotificationService _notificationService;

        // In-memory activity log storage
        private readonly BindingList<ActivityLogEntry> _activityLog = new();

        public Form1()
        {
            InitializeComponent();
            var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<LibraryDbContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;")
                .Options;
            _context = new LibraryDbContext(options);
            _bookRepository = new BookRepository(_context);
            _checkoutService = new BookCheckoutService(_context);
            _notificationService = new NotificationService();
            _notificationService.Subscribe(_checkoutService);
            WireEvents();
        }

        public Form1(LibraryDbContext context) : this()
        {
            _context = context;
            _bookRepository = new BookRepository(_context);
            _checkoutService = new BookCheckoutService(_context);
            _notificationService = new NotificationService();
            _notificationService.Subscribe(_checkoutService);
            Load += async (_, __) => await SeedDataAsync();
        }

        private void WireEvents()
        {
            // Define activity log columns (must exist before binding)
            dgvActivityLog.AutoGenerateColumns = false;
            dgvActivityLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "Timestamp", HeaderText = "Timestamp", DataPropertyName = "Timestamp" });
            dgvActivityLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "ActivityType", HeaderText = "Activity Type", DataPropertyName = "ActivityType" });
            dgvActivityLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "Details", HeaderText = "Details", DataPropertyName = "Details" });

            // Bind activity log grid once
            dgvActivityLog.DataSource = _activityLog;

            // Search
            txtSearch.TextChanged += async (_, __) => await RefreshBooksAsync();

            // Grid selection -> populate checkout
            dgvBooks.SelectionChanged += DgvBooks_SelectionChanged;

            // Checkout
            btnProcessCheckout.Click += async (_, __) => await BtnProcessCheckout_Click();

            // Fee calculator
            btnCalculateFee.Click += (_, __) => BtnCalculateFee_Click();

            // Add book
            btnAddBook.Click += async (_, __) => await BtnAddBook_Click();

            // Numeric up/down label sync
            numDaysLate.ValueChanged += (_, __) =>
            {
                lblDaysLate.Text = $"Days Late:   {(int)numDaysLate.Value}";
            };
        }

        private async Task SeedDataAsync()
        {
            await _context.Database.EnsureCreatedAsync();

            if (!_context.Books.Any())
            {
                var author1 = new Author { Name = "J.K. Rowling" };
                var author2 = new Author { Name = "Stephen King" };
                var author3 = new Author { Name = "George R.R. Martin" };

                var book1 = new Book { Isbn = "978-0747532699", Title = "Harry Potter", Quantity = 5, Year = 1997, Status = "Available", IsReference = true };
                var book2 = new Book { Isbn = "978-0307743657", Title = "The Shining", Quantity = 3, Year = 1977, Status = "Available", IsReference = false };
                var book3 = new Book { Isbn = "978-0553386790", Title = "A Game of Thrones", Quantity = 4, Year = 1996, Status = "Available", IsReference = false };
                var book4 = new Book { Isbn = "978-0199535569", Title = "Oxford Dictionary", Quantity = 2, Year = 2020, Status = "Available", IsReference = false };

                book1.BookAuthors.Add(new BookAuthor { Author = author1 });
                book2.BookAuthors.Add(new BookAuthor { Author = author2 });
                book3.BookAuthors.Add(new BookAuthor { Author = author3 });
                book3.BookAuthors.Add(new BookAuthor { Author = author1 });
                book4.BookAuthors.Add(new BookAuthor { Author = author2 });

                _context.Books.AddRange(book1, book2, book3, book4);
                await _context.SaveChangesAsync();
            }

            await RefreshBooksAsync();
        }

        private async Task RefreshBooksAsync()
        {
            var books = await _bookRepository.SearchBooksAsync(txtSearch.Text);
            dgvBooks.DataSource = books.Select(b => new
            {
                b.Id,
                b.Title,
                b.Isbn,
                Author = string.Join(", ", b.BookAuthors.Select(ba => ba.Author.Name)),
                b.Status,
                b.IsReference,
                b.Year,
                b.Quantity
            }).ToList();
        }

        private void DgvBooks_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0) return;

            var row = dgvBooks.SelectedRows[0];

            txtCheckoutId.Text = row.Cells["Id"].Value?.ToString() ?? "";
            txtCheckoutTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
            txtCheckoutQty.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
            lblCheckoutStatus.Text = row.Cells["Status"].Value?.ToString() ?? "";
        }

        private async Task BtnProcessCheckout_Click()
        {
            if (!int.TryParse(txtCheckoutId.Text, out int bookId))
            {
                MessageBox.Show("Please select a book from the grid.");
                return;
            }

            try
            {
                await _checkoutService.CheckoutBookAsync(bookId);
                MessageBox.Show($"Book '{txtCheckoutTitle.Text}' checked out successfully!");

                AddActivityLog("Checkout", $"Checked out Book ID {bookId} - {txtCheckoutTitle.Text}");
                await RefreshBooksAsync();

                // Refresh checkout panel with updated quantity / status
                var book = await _checkoutService.GetBookForCheckoutAsync(bookId);
                if (book != null)
                {
                    txtCheckoutQty.Text = book.Quantity.ToString();
                    lblCheckoutStatus.Text = book.Status;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Checkout failed: {ex.Message}");
            }
        }

        private void BtnCalculateFee_Click()
        {
            int days = (int)numDaysLate.Value;
            if (days <= 0)
            {
                lblFeeResult.Text = "$0.00";
                return;
            }

            ILateFeeStrategy strategy = cmbMemberType.SelectedItem switch
            {
                "Student" => new StudentFeeStrategy(),
                "Faculty" => new FacultyFeeStrategy(),
                "Guest" => new GuestFeeStrategy(),
                _ => new GuestFeeStrategy()
            };

            var member = new ConcreteMember(strategy) { Name = cmbMemberType.SelectedItem?.ToString() ?? "Member" };
            decimal fee = member.CalculateFee(days);
            lblFeeResult.Text = $"${fee:F2}";

            AddActivityLog("Fee Calc", $"Member: {member.Name}, Days: {days}, Fee: ${fee:F2}");
        }

        private async Task BtnAddBook_Click()
        {
            var title = txtAddTitle.Text.Trim();
            var isbn = txtAddIsbn.Text.Trim();
            var authorName = txtAddAuthor.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(isbn) || string.IsNullOrWhiteSpace(authorName))
            {
                MessageBox.Show("Please fill in Title, ISBN, and Author.");
                return;
            }

            if (!int.TryParse(txtAddYear.Text, out int year))
            {
                MessageBox.Show("Please enter a valid Year.");
                return;
            }

            if (!int.TryParse(txtAddQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid Quantity.");
                return;
            }

            // Check for duplicate ISBN
            var existing = await _context.Books.FirstOrDefaultAsync(b => b.Isbn == isbn);
            if (existing != null)
            {
                MessageBox.Show("A book with this ISBN already exists.");
                return;
            }

            var author = await _context.Authors.FirstOrDefaultAsync(a => a.Name == authorName)
                         ?? new Author { Name = authorName };

            var book = new Book
            {
                Title = title,
                Isbn = isbn,
                Year = year,
                Quantity = quantity,
                Status = quantity > 0 ? "Available" : "Out of Stock",
                IsReference = false
            };

            book.BookAuthors.Add(new BookAuthor { Author = author });

            await _bookRepository.AddBookAsync(book);

            MessageBox.Show($"Book '{title}' added successfully!");
            AddActivityLog("Add Book", $"Added '{title}' (ISBN: {isbn})");

            // Clear fields
            txtAddTitle.Clear();
            txtAddIsbn.Clear();
            txtAddYear.Clear();
            txtAddQuantity.Clear();
            txtAddAuthor.Clear();

            await RefreshBooksAsync();
        }

        private void AddActivityLog(string activityType, string details)
        {
            _activityLog.Insert(0, new ActivityLogEntry
            {
                Timestamp = DateTime.Now.ToString("g"),
                ActivityType = activityType,
                Details = details
            });
        }

        private class ConcreteMember : Member
        {
            public ConcreteMember(ILateFeeStrategy strategy) : base(strategy) { }
        }
    }

    public class ActivityLogEntry
    {
        public string Timestamp { get; set; } = string.Empty;
        public string ActivityType { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
    }
}
