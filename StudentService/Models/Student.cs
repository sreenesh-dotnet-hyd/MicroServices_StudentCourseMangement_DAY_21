using System;
using System.Collections.Generic;

namespace StudentService.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string? StudentName { get; set; }

    public int? CourseId { get; set; }

    public string? CourseTitle { get; set; }
}
