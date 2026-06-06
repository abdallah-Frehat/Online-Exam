using System;
using System.Collections.Generic;

namespace OnlineExam.UI.DBEntities;

public partial class Course
{
    public int CoursesId { get; set; }

    public string CoursesName { get; set; } = null!;

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
