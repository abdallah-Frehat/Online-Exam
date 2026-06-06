using System;
using System.Collections.Generic;

namespace Hope.UI.DBEntities;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public string FullName { get; set; }

    public string Subject { get; set; }

    public string Mobile { get; set; }

    public virtual ICollection<StudentTeacher> StudentTeachers { get; set; } = new List<StudentTeacher>();
}
