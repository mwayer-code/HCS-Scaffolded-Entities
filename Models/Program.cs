using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class Program
{
    public int ProgramId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<ProgramFacility> ProgramFacilities { get; set; } = new List<ProgramFacility>();

    public virtual ICollection<UserTable> Users { get; set; } = new List<UserTable>();
}
