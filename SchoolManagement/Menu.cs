using System;
using System.Collections.Generic;
using System.Text;
using SchoolManagement.Data;

namespace SchoolManagement
{
    internal class Menu
    {
        public static void ShowMenu(SchoolDbContext context)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("        SCHOOL MANAGEMENT");
                Console.WriteLine("==================================");
                Console.WriteLine();
                Console.WriteLine("1. Visa alla studenter");
                Console.WriteLine("2. Visa studenter i en klass");
                Console.WriteLine("3. Lägg till en ny student");
                Console.WriteLine("4. Visa personal");
                Console.WriteLine("5. Lägg till ny personal");
                Console.WriteLine("6. Visa snittbetyg per årskull");
                Console.WriteLine("7. Visa antal lärare per avdelning");
                Console.WriteLine("8. Visa studenter, klasser, kurser och betyg");
                Console.WriteLine("9. Visa aktiva kurser");
                Console.WriteLine("10. Sätt betyg på en student");
                Console.WriteLine("0. Avsluta");
                Console.WriteLine();

                Console.Write("Välj ett alternativ: ");
                string? choice = Console.ReadLine();

                Console.Clear();

                // Handle the user's menu selection
                switch (choice)
                {
                    case "1":
                        StudentService.ShowAllStudents(context);
                        break;

                    case "2":
                        StudentService.ShowStudentsByClass(context);
                        break;

                    case "3":
                        StudentService.AddStudent(context);
                        break;

                    case "4":
                        StaffService.ShowStaff(context);
                        break;

                    case "5":
                        StaffService.AddStaff(context);
                        break;

                    case "6":
                        GradeService.ShowAverageGradeByYear(context);
                        break;

                    case "7":
                        StaffService.ShowTeachersByDepartment(context);
                        break;

                    case "8":
                        StudentService.ShowStudentsWithCourses(context);
                        break;

                    case "9":
                        CourseService.ShowActiveCourses(context);
                        break;

                    case "10":
                        GradeService.SetGrade(context);
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("Programmet avslutas.");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        break;
                }

                // Wait before returning to the main menu
                if (isRunning)
                {
                    Console.WriteLine();
                    Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
                    Console.ReadKey();
                }
            }
        }
    }
}