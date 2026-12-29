using System;
using System.Collections.Generic;

namespace SchoolManagement.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int RegistrationId { get; set; }

    public int TeacherId { get; set; }

    public int GradeTypeId { get; set; }

    public DateOnly GradeDate { get; set; }

    public virtual GradeType GradeType { get; set; } = null!;

    public virtual CourseRegistration Registration { get; set; } = null!;

    public virtual Staff Teacher { get; set; } = null!;
}
