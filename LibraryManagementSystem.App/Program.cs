using LibraryManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;";

            var options = new DbContextOptionsBuilder<LibraryDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            using var context = new LibraryDbContext(options);
            // Force a clean schema so new entity properties (Status, IsReference, Year) are present
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            Application.Run(new Form1(context));
        }
    }
}
