using System;
using System.Collections.Generic;

namespace OnlineExam.UI.DBEntities;

public partial class Student
{
    public int StundentId { get; set; }

    public string FullName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public bool Gender { get; set; }

    public int NationalityId { get; set; }

    public string Mobile { get; set; } = null!;

    public virtual Nationality Nationality { get; set; } = null!;

    public virtual ICollection<StudentQuestion> StudentQuestions { get; set; } = new List<StudentQuestion>();
}
