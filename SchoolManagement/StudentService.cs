using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;
using SchoolManagement.Models;

namespace SchoolManagement
{
    internal class StudentService
    {
        // Display all students from the database
        public static void ShowAllStudents(SchoolDbContext context)
        {
            Console.WriteLine("=== ALLA STUDENTER ===");
            Console.WriteLine();

            var students = context.Students.AsQueryable();

            SortAndDisplayStudents(students, "ALLA STUDENTER");
        }

        // Display all students with their classes, courses and grades
        public static void ShowStudentsWithCourses(SchoolDbContext context)
        {
            Console.WriteLine("=== STUDENTER, KURSER OCH BETYG ===");
            Console.WriteLine();

            // Get students and sort them by class and name
            var students = context.Students
                .OrderBy(s => s.Class.ClassName)
                .ThenBy(s => EF.Functions.Collate(
                    s.LastName, "Finnish_Swedish_CI_AS"))
                .ThenBy(s => s.FirstName)
                .ThenBy(s => s.StudentId)
                .Select(s => new
                {
                    s.FirstName,
                    s.LastName,
                    s.Class.ClassName,

                    // Get the registered courses for each student
                    Courses = s.CourseRegistrations
                        .OrderBy(r => r.Course.CourseName)
                        .Select(r => new
                        {
                            r.Course.CourseName,
                            r.IsCompleted,

                            // Check if the student has received a grade
                            Grade = r.Grade == null
                                ? "Ej satt"
                                : r.Grade.GradeType.GradeLetter
                        })
                        .ToList()
                })
                .ToList();

            // Check if any students were found
            if (students.Count == 0)
            {
                Console.WriteLine("Inga studenter hittades.");
                return;
            }

            // Display each student and their class
            foreach (var student in students)
            {
                Console.WriteLine();
                Console.WriteLine(
                    $"{student.FirstName} {student.LastName} " +
                    $"({student.ClassName})");

                Console.WriteLine(new string('-', 50));

                // Check if the student has any registered courses
                if (student.Courses.Count == 0)
                {
                    Console.WriteLine("Inga registrerade kurser.");
                    continue;
                }

                // Display courses, status and grades
                foreach (var course in student.Courses)
                {
                    string status = course.IsCompleted
                        ? "Avslutad"
                        : "Pågående";

                    Console.WriteLine(
                        $"{course.CourseName,-22}" +
                        $"{status,-12}" +
                        $"Betyg: {course.Grade}");
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Antal studenter: {students.Count}");
        }

        // Display available classes and return the selected class
        private static Class? SelectClass(SchoolDbContext context)
        {
            // Get all available classes
            var classes = context.Classes
                .OrderBy(c => c.ClassName)
                .ToList();

            if (classes.Count == 0)
            {
                Console.WriteLine("Inga klasser hittades.");
                return null;
            }

            Console.WriteLine("=== VÄLJ KLASS ===");
            Console.WriteLine();

            // Display classes using sequential numbers
            for (int i = 0; i < classes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {classes[i].ClassName}");
            }

            Console.WriteLine();
            Console.Write("Välj en klass: ");

            // Validate user input
            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > classes.Count)
            {
                Console.WriteLine("Ogiltigt val.");
                return null;
            }

            // Return the selected class with its actual database ID
            return classes[choice - 1];
        }

        // Display students from a selected class
        public static void ShowStudentsByClass(SchoolDbContext context)
        {
            var selectedClass = SelectClass(context);

            if (selectedClass == null)
            {
                return;
            }

            Console.Clear();

            Console.WriteLine($"=== KLASS {selectedClass.ClassName} ===");
            Console.WriteLine();

            // Get students from the selected class
            var students = context.Students
                .Where(s => s.ClassId == selectedClass.ClassId);

            // Sort and display students
            SortAndDisplayStudents(students, $"KLASS {selectedClass.ClassName}");
        }

        // Add a new student to the database
        public static void AddStudent(SchoolDbContext context)
        {
            Console.WriteLine("=== LÄGG TILL NY STUDENT ===");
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

            // Enter personal identity number
            Console.Write("Ange personnummer (ÅÅÅÅMMDD-XXXX): ");
            string? personalNumber = Console.ReadLine()?.Trim();

            // Validate personal number format
            if (string.IsNullOrWhiteSpace(personalNumber) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    personalNumber, @"^[0-9]{8}-[0-9]{4}$"))
            {
                Console.WriteLine("Ogiltigt format på personnummer.");
                return;
            }

            // Check if the personal number already exists
            bool studentExists = context.Students
                .Any(s => s.PersonalNumber == personalNumber);

            if (studentExists)
            {
                Console.WriteLine("Personnumret finns redan i databasen.");
                return;
            }

            Console.WriteLine();

            // Select a class for the new student
            var selectedClass = SelectClass(context);

            if (selectedClass == null)
            {
                return;
            }

            // Create a new student object
            var newStudent = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                PersonalNumber = personalNumber,
                ClassId = selectedClass.ClassId
            };

            // Save the student to the database
            try
            {
                context.Students.Add(newStudent);
                context.SaveChanges();

                Console.WriteLine();
                Console.WriteLine("Studenten har lagts till!");
                Console.WriteLine($"Namn: {firstName} {lastName}");
                Console.WriteLine($"Klass: {selectedClass.ClassName}");
            }
            catch (DbUpdateException)
            {
                context.Entry(newStudent).State = EntityState.Detached;

                Console.WriteLine("Kunde inte spara studenten.");
            }
        }

        // Allow the user to select sorting options
        private static void SortAndDisplayStudents(
            IQueryable<Student> students, string title)
        {
            Console.WriteLine("Välj sortering:");
            Console.WriteLine();
            Console.WriteLine("1. Förnamn (A-Ö)");
            Console.WriteLine("2. Förnamn (Ö-A)");
            Console.WriteLine("3. Efternamn (A-Ö)");
            Console.WriteLine("4. Efternamn (Ö-A)");
            Console.WriteLine();

            Console.Write("Välj ett alternativ: ");
            string? choice = Console.ReadLine();

            // Apply sorting using Swedish alphabetical order
            switch (choice)
            {
                case "1":
                    students = students.OrderBy(s =>
                        EF.Functions.Collate(
                            s.FirstName, "Finnish_Swedish_CI_AS"));
                    break;

                case "2":
                    students = students.OrderByDescending(s =>
                        EF.Functions.Collate(
                            s.FirstName, "Finnish_Swedish_CI_AS"));
                    break;

                case "3":
                    students = students.OrderBy(s =>
                        EF.Functions.Collate(
                            s.LastName, "Finnish_Swedish_CI_AS"));
                    break;

                case "4":
                    students = students.OrderByDescending(s =>
                        EF.Functions.Collate(
                            s.LastName, "Finnish_Swedish_CI_AS"));
                    break;

                default:
                    Console.WriteLine("Ogiltigt val.");
                    return;
            }

            // Execute the database query
            var studentList = students.ToList();

            Console.Clear();

            Console.WriteLine($"=== {title} ===");
            Console.WriteLine();

            // Check if any students were found
            if (studentList.Count == 0)
            {
                Console.WriteLine("Inga studenter hittades.");
                return;
            }

            // Display table headers
            Console.WriteLine(
                $"{"Nr",-8}{"Förnamn",-20}{"Efternamn",-20}");

            Console.WriteLine(new string('-', 48));

            // Display students using sequential numbers
            for (int i = 0; i < studentList.Count; i++)
            {
                var student = studentList[i];

                Console.WriteLine(
                    $"{i + 1,-8}" +
                    $"{student.FirstName,-20}" +
                    $"{student.LastName,-20}");
            }

            Console.WriteLine();
            Console.WriteLine($"Antal studenter: {studentList.Count}");
        }
    }
}