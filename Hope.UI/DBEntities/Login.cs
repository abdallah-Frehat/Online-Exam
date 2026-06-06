using System;
using System.Collections.Generic;

namespace Hope.UI.DBEntities;

public partial class Login
{
    public int Id { get; set; }

    public string UserName { get; set; }

    public int? StudentId { get; set; }

    public virtual Student Student { get; set; }
}
