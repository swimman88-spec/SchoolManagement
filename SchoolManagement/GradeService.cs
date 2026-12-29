using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using SchoolManagement.Data;
using SchoolManagement.Models;

namespace SchoolManagement
{
    internal class GradeService
    {
        public static void SetGrade(SchoolDbContext context)
        {
            Console.WriteLine("=== SÄTT BETYG ===\n");

            try
            {
                // Get active registrations without grades
                var openRegistrations = context.CourseRegistrations
                    .Where(r => r.Course.IsActive &&
                                !r.IsCompleted &&
                                r.Grade == null);

                var registrations = openRegistrations
                    .OrderBy(r => r.Student.Class.ClassName)
                    .ThenBy(r => r.Student.LastName)
                    .Select(r => new
                    {
                        r.RegistrationId,
                        r.Student.FirstName,
                        r.Student.LastName,
                        r.Student.Class.ClassName,
                        r.Course.CourseName
                    })
                    .ToList();

                // Check if any registrations were found
                if (registrations.Count == 0)
                {
                    Console.WriteLine("Inga studenter väntar på betyg.");
                    return;
                }

                // Display students and courses
                for (int i = 0; i < registrations.Count; i++)
                {
                    var student = registrations[i];

                    Console.WriteLine(
                        $"{i + 1}. {student.FirstName} {student.LastName} " +
                        $"({student.ClassName}) - {student.CourseName}");
                }

                // Select a student and course
                Console.Write("\nVälj student: ");

                if (!int.TryParse(Console.ReadLine(), out int choice) ||
                    choice < 1 || choice > registrations.Count)
                {
                    Console.WriteLine("Ogiltigt val.");
                    return;
                }

                var selected = registrations[choice - 1];

                // Get all teachers
                var teachers = context.Staff
                    .Where(s => s.Position.PositionName == "Lärare")
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .ToList();

                if (teachers.Count == 0)
                {
                    Console.WriteLine("Inga lärare hittades.");
                    return;
                }

                // Display teachers
                Console.WriteLine("\n=== LÄRARE ===\n");

                for (int i = 0; i < teachers.Count; i++)
                {
                    Console.WriteLine(
                        $"{i + 1}. {teachers[i].FirstName} " +
                        $"{teachers[i].LastName}");
                }

                // Select a teacher
                Console.Write("\nVälj lärare: ");

                if (!int.TryParse(Console.ReadLine(), out int teacherChoice) ||
                    teacherChoice < 1 || teacherChoice > teachers.Count)
                {
                    Console.WriteLine("Ogiltigt val.");
                    return;
                }

                var teacher = teachers[teacherChoice - 1];

                // Enter and validate the grade
                Console.Write("\nAnge betyg (A-F): ");

                string? gradeLetter = Console.ReadLine()?.Trim().ToUpper();

                var gradeType = context.GradeTypes
                    .SingleOrDefault(g => g.GradeLetter == gradeLetter);

                if (gradeType == null)
                {
                    Console.WriteLine("Ogiltigt betyg.");
                    return;
                }

                // Confirm before saving
                Console.WriteLine($"\nStudent: {selected.FirstName} {selected.LastName}");
                Console.WriteLine($"Kurs: {selected.CourseName}");
                Console.WriteLine($"Lärare: {teacher.FirstName} {teacher.LastName}");
                Console.WriteLine($"Betyg: {gradeType.GradeLetter}");

                Console.Write("\nVill du spara betyget? (j/n): ");

                if (Console.ReadLine()?.Trim().ToLower() != "j")
                {
                    Console.WriteLine("Betygsättningen avbröts.");
                    return;
                }

                // Check that the registration is still open
                var registration = openRegistrations
                    .SingleOrDefault(r =>
                        r.RegistrationId == selected.RegistrationId);

                if (registration == null)
                {
                    Console.WriteLine("Registreringen är inte längre öppen.");
                    return;
                }

                // Create a new grade
                var grade = new Grade
                {
                    RegistrationId = registration.RegistrationId,
                    TeacherId = teacher.StaffId,
                    GradeTypeId = gradeType.GradeTypeId,
                    GradeDate = DateOnly.FromDateTime(DateTime.Today)
                };

                // Save the grade and complete the registration
                context.Grades.Add(grade);
                registration.IsCompleted = true;

                context.SaveChanges();

                Console.WriteLine("\nBetyget har sparats!");
            }
            catch (DbUpdateException)
            {
                Console.WriteLine("Ett fel uppstod när betyget skulle sparas.");
            }
            catch (SqlException)
            {
                Console.WriteLine("Ett databasfel uppstod.");
            }
            finally
            {
                context.ChangeTracker.Clear();
            }
        }

        // Display average grades grouped by birth year
        public static void ShowAverageGradeByYear(SchoolDbContext context)
        {
            Console.WriteLine("=== SNITTBETYG PER ÅRSKULL ===");
            Console.WriteLine();

            // Get grades and group students by birth year
            var statistics = context.Grades
                .GroupBy(g => g.Registration.Student.PersonalNumber.Substring(0, 4))
                .Select(group => new
                {
                    BirthYear = group.Key,

                    NumberOfStudents = group
                        .Select(g => g.Registration.StudentId)
                        .Distinct()
                        .Count(),

                    NumberOfGrades = group.Count(),

                    AverageGrade = group
                        .Average(g => g.GradeType.GradeValue),

                    HighestGrade = group
                        .Max(g => g.GradeType.GradeValue),

                    LowestGrade = group
                        .Min(g => g.GradeType.GradeValue)
                })
                .OrderBy(g => g.BirthYear)
                .ToList();

            // Check if any grades were found
            if (statistics.Count == 0)
            {
                Console.WriteLine("Inga betyg hittades.");
                return;
            }

            // Display table headers
            Console.WriteLine(
                $"{"Årskull",-12}" +
                $"{"Studenter",-12}" +
                $"{"Betyg",-10}" +
                $"{"Snitt",-12}" +
                $"{"Högsta",-12}" +
                $"{"Lägsta",-12}");

            Console.WriteLine(new string('-', 70));

            // Display statistics for each birth year
            foreach (var item in statistics)
            {
                Console.WriteLine(
                    $"{item.BirthYear,-12}" +
                    $"{item.NumberOfStudents,-12}" +
                    $"{item.NumberOfGrades,-10}" +
                    $"{item.AverageGrade,-12:F2}" +
                    $"{item.HighestGrade,-12:F2}" +
                    $"{item.LowestGrade,-12:F2}");
            }
        }
    }
}