using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class RevenueCode
{
    public string RevenueCode1 { get; set; } = null!;

    public string? ShortDescription { get; set; }

    public string? LongDescription { get; set; }

    public virtual ICollection<ChargeDefinition> ChargeDefinitions { get; set; } = new List<ChargeDefinition>();
}
