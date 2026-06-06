using System;
using System.Collections.Generic;

namespace Hope.UI.DBEntities;

public partial class User
{
    public int Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string Mobile { get; set; }

    public bool? Gender { get; set; }
}
