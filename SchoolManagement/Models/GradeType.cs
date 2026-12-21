using System;
using System.Collections.Generic;

namespace SchoolManagement.Models;

public partial class GradeType
{
    public int GradeTypeId { get; set; }

    public string GradeLetter { get; set; } = null!;

    public decimal GradeValue { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
