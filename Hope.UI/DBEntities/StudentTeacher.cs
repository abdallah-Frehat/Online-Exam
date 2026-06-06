using System;
using System.Collections.Generic;

namespace Hope.UI.DBEntities;

public partial class StudentTeacher
{
    public int Id { get; set; }

    public int? StudentId { get; set; }

    public int? TeacherId { get; set; }

    public int? ClassId { get; set; }

    public int? Mark { get; set; }

    public virtual Student Student { get; set; }

    public virtual Teacher Teacher { get; set; }
}
