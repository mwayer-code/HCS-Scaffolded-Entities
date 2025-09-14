using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class EducationLevel
{
    public byte EducationId { get; set; }

    public string EducationLevelName { get; set; } = null!;

    public string? EducationLevelDescription { get; set; }

    public virtual ICollection<BirthFather> BirthFathers { get; set; } = new List<BirthFather>();

    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
