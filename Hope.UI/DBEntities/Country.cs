using System;
using System.Collections.Generic;

namespace Hope.UI.DBEntities;

public partial class Country
{
    public int CountryId { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
