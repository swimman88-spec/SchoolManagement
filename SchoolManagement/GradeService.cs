using SchoolManagement.Data;

namespace SchoolManagement
{
    internal class GradeService
    {
        // Display average grades grouped by birth year
        public static void ShowAverageGradeByYear(SchoolDbContext context)
        {
            Console.WriteLine("=== SNITTBETYG PER ÅRSKULL ===");
            Console.WriteLine();

            // Get grades and group students by birth year
            var statistics = context.Grades
                .GroupBy(g => g.Student.PersonalNumber.Substring(0, 4))
                .Select(group => new
                {
                    BirthYear = group.Key,

                    NumberOfStudents = group
                        .Select(g => g.StudentId)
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