using System;
using System.Collections.Generic;

namespace Hope.UI.DBEntities;

public partial class Student
{
    public int StudentId { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public int? CountryId { get; set; }

    public string NationalNumber { get; set; }

    public string Email { get; set; }

    public string Username { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual Country Country { get; set; }

    public virtual ICollection<Login> Logins { get; set; } = new List<Login>();

    public virtual ICollection<StudentTeacher> StudentTeachers { get; set; } = new List<StudentTeacher>();
}
