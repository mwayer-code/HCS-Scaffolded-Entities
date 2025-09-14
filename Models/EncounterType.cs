using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class EncounterType
{
    public int EncounterTypeId { get; set; }

    public string Name { get; set; } = null!;

    public DateTime LastModified { get; set; }

    public virtual ICollection<Encounter> Encounters { get; set; } = new List<Encounter>();
}
