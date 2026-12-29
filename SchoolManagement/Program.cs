using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;

namespace SchoolManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Configure the database connection
            var options = new DbContextOptionsBuilder<SchoolDbContext>()
                .UseSqlServer("Server=localhost;Database=SchoolDB_Lab4;Trusted_Connection=True;TrustServerCertificate=True;")
                .Options;

            // Create a database context
            using var context = new SchoolDbContext(options);

            // Check the database connection
            if (context.Database.CanConnect())
            {
                // Start the main menu
                Menu.ShowMenu(context);
            }
            else
            {
                Console.WriteLine("Kunde inte ansluta till databasen.");
                Console.ReadKey();
            }
        }
    }
}