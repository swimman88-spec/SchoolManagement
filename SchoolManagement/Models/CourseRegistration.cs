using System;
using System.Collections.Generic;

namespace SchoolManagement.Models;

public partial class CourseRegistration
{
    public int RegistrationId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public bool IsCompleted { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Grade? Grade { get; set; }

    public virtual Student Student { get; set; } = null!;
}
