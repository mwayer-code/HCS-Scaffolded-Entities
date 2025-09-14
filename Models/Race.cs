using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class Race
{
    public byte RaceId { get; set; }

    public string Name { get; set; } = null!;

    public string? Category { get; set; }

    public DateTime LastModified { get; set; }

    public int? WhiacCode { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<PatientRace> PatientRaces { get; set; } = new List<PatientRace>();

    public virtual ICollection<BirthFather> BirthFathers { get; set; } = new List<BirthFather>();
}
