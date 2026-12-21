using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;
using SchoolManagement.Models;

namespace SchoolManagement
{
    internal class StaffService
    {
        // Display all employees or filter by position
        public static void ShowStaff(SchoolDbContext context)
        {
            Console.WriteLine("=== VISA PERSONAL ===");
            Console.WriteLine();

            // Get all available positions
            var positions = context.Positions
                .OrderBy(p => p.PositionName)
                .ToList();

            Console.WriteLine("0. Visa all personal");

            // Display positions using sequential numbers
            for (int i = 0; i < positions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {positions[i].PositionName}");
            }

            Console.WriteLine();
            Console.Write("Välj en kategori: ");

            // Validate user input
            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 || choice > positions.Count)
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }

            // Get employees and their positions
            var staff = context.Set<Staff>()
                .Include(s => s.Position)
                .AsQueryable();

            // Get the actual database ID from the selected position
            if (choice != 0)
            {
                int positionId = positions[choice - 1].PositionId;

                staff = staff.Where(s => s.PositionId == positionId);
            }

            // Sort employees by last name
            var staffList = staff
                .OrderBy(s => EF.Functions.Collate(
                    s.LastName, "Finnish_Swedish_CI_AS"))
                .ThenBy(s => s.FirstName)
                .ThenBy(s => s.StaffId)
                .ToList();

            Console.Clear();
            Console.WriteLine("=== PERSONALLISTA ===");
            Console.WriteLine();

            // Check if any employees were found
            if (staffList.Count == 0)
            {
                Console.WriteLine("Ingen personal hittades.");
                return;
            }

            // Display table headers
            Console.WriteLine(
                $"{"Nr",-8}{"Förnamn",-20}{"Efternamn",-20}{"Befattning",-25}");

            Console.WriteLine(new string('-', 75));

            // Display employees using sequential numbers
            for (int i = 0; i < staffList.Count; i++)
            {
                var employee = staffList[i];

                Console.WriteLine(
                    $"{i + 1,-8}" +
                    $"{employee.FirstName,-20}" +
                    $"{employee.LastName,-20}" +
                    $"{employee.Position.PositionName,-25}");
            }

            Console.WriteLine();
            Console.WriteLine($"Antal anställda: {staffList.Count}");
        }

        // Add a new employee to the database
        public static void AddStaff(SchoolDbContext context)
        {
            Console.WriteLine("=== LÄGG TILL NY PERSONAL ===");
            Console.WriteLine();

            // Enter first and last name
            Console.Write("Ange förnamn: ");
            string? firstName = Console.ReadLine()?.Trim();

            Console.Write("Ange efternamn: ");
            string? lastName = Console.ReadLine()?.Trim();

            // Validate first and last name
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                firstName.Length > 50 ||
                lastName.Length > 50)
            {
                Console.WriteLine("Ogiltigt namn.");
                return;
            }

            // Get all available positions
            var positions = context.Positions
                .OrderBy(p => p.PositionName)
                .ToList();

            Console.WriteLine();
            Console.WriteLine("Tillgängliga befattningar:");
            Console.WriteLine();

            // Display positions using sequential numbers
            for (int i = 0; i < positions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {positions[i].PositionName}");
            }

            Console.WriteLine();
            Console.Write("Välj en befattning: ");

            // Validate the selected position
            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > positions.Count)
            {
                Console.WriteLine("Ogiltig befattning.");
                return;
            }

            // Get the actual database ID
            int positionId = positions[choice - 1].PositionId;

            // Create a new employee object
            var newStaff = new Staff
            {
                FirstName = firstName,
                LastName = lastName,
                PositionId = positionId
            };

            // Save the employee to the database
            try
            {
                context.Set<Staff>().Add(newStaff);
                context.SaveChanges();

                Console.WriteLine();
                Console.WriteLine("Den anställda har lagts till!");
                Console.WriteLine($"Namn: {firstName} {lastName}");
                Console.WriteLine(
                    $"Befattning: {positions[choice - 1].PositionName}");
            }
            catch (DbUpdateException)
            {
                context.Entry(newStaff).State = EntityState.Detached;

                Console.WriteLine("Kunde inte spara den anställda.");
            }
        }
    }
}