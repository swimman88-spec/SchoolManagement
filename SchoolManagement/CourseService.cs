using SchoolManagement.Data;

namespace SchoolManagement
{
    internal class CourseService
    {
        // Display all active courses
        public static void ShowActiveCourses(SchoolDbContext context)
        {
            Console.WriteLine("=== AKTIVA KURSER ===");
            Console.WriteLine();

            // Get active courses and sort them by name
            var courses = context.Courses
                .Where(c => c.IsActive)
                .OrderBy(c => c.CourseName)
                .Select(c => c.CourseName)
                .ToList();

            // Check if any active courses were found
            if (courses.Count == 0)
            {
                Console.WriteLine("Inga aktiva kurser hittades.");
                return;
            }

            // Display courses using sequential numbers
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {courses[i]}");
            }

            Console.WriteLine();
            Console.WriteLine($"Antal aktiva kurser: {courses.Count}");
        }
    }
}