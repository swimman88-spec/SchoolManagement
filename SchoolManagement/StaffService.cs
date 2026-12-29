using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;
using SchoolManagement.Models;
using System.Globalization;

namespace SchoolManagement
{
    internal class StaffService
    {
        // Display the number of teachers in each department
        public static void ShowTeachersByDepartment(SchoolDbContext context)
        {
            Console.WriteLine("=== LÄRARE PER AVDELNING ===");
            Console.WriteLine();

            // Get all departments and count their teachers
            var departments = context.Departments
                .OrderBy(d => d.DepartmentName)
                .Select(d => new
                {
                    d.DepartmentName,

                    TeacherCount = d.Staff
                        .Count(s => s.Position.PositionName == "Lärare")
                })
                .ToList();

            // Check if any departments were found
            if (departments.Count == 0)
            {
                Console.WriteLine("Inga avdelningar hittades.");
                return;
            }

            // Display table headers
            Console.WriteLine($"{"Avdelning",-32}{"Antal lärare",12}");

            Console.WriteLine(new string('-', 44));

            // Display each department and its number of teachers
            foreach (var department in departments)
            {
                Console.WriteLine(
                    $"{department.DepartmentName,-32}" +
                    $"{department.TeacherCount,12}");
            }
        }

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
            Console.WriteLine($"{"Nr",-8}{"Förnamn",-20}{"Efternamn",-20}{"Befattning",-25}");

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

            // Get all departments
            var departments = context.Departments
                .OrderBy(d => d.DepartmentName)
                .ToList();

            if (departments.Count == 0)
            {
                Console.WriteLine("Inga avdelningar hittades.");
                return;
            }

            // Display departments
            Console.WriteLine("\n=== AVDELNINGAR ===\n");

            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i].DepartmentName}");
            }

            // Select a department
            Console.Write("\nVälj avdelning: ");

            if (!int.TryParse(Console.ReadLine(), out int departmentChoice) ||
                departmentChoice < 1 ||
                departmentChoice > departments.Count)
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }

            int departmentId = departments[departmentChoice - 1].DepartmentId;

            // Enter and validate the hire date
            Console.Write("Ange anställningsdatum (YYYY-MM-DD): ");

            if (!DateOnly.TryParseExact(
                Console.ReadLine()?.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly hireDate) ||
                hireDate > DateOnly.FromDateTime(DateTime.Today))
            {
                Console.WriteLine("Ogiltigt anställningsdatum.");
                return;
            }

            // Enter and validate the monthly salary
            Console.Write("Ange månadslön: ");

            string? salaryInput = Console.ReadLine()?.Trim().Replace(',', '.');

            if (!decimal.TryParse(
                salaryInput,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal monthlySalary) ||
                monthlySalary <= 0 ||
                monthlySalary > 99999999.99m ||
                decimal.Round(monthlySalary, 2) != monthlySalary)
            {
                Console.WriteLine("Ogiltig månadslön.");
                return;
            }

            // Create a new employee object
            var newStaff = new Staff
            {
                FirstName = firstName,
                LastName = lastName,
                PositionId = positionId,
                DepartmentId = departmentId,
                HireDate = hireDate,
                MonthlySalary = monthlySalary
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