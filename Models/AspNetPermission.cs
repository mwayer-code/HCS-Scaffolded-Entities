using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class AspNetPermission
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string ModuleOrForm { get; set; } = null!;

    public virtual ICollection<AspNetRole> Roles { get; set; } = new List<AspNetRole>();
}
