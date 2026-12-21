using System;
using System.Collections.Generic;

namespace SchoolManagement.Models;

public partial class RecentGrade
{
    public int GradeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string ClassName { get; set; } = null!;

    public string CourseName { get; set; } = null!;

    public string GradeLetter { get; set; } = null!;

    public decimal GradeValue { get; set; }

    public DateOnly GradeDate { get; set; }

    public string Teacher { get; set; } = null!;
}
