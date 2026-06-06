using System;
using System.Collections.Generic;

namespace OnlineExam.UI.DBEntities;

public partial class Nationality
{
    public int NationalityId { get; set; }

    public string NationalityName { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
