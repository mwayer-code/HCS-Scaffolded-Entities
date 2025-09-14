using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class Dosage
{
    public int DosageId { get; set; }

    public decimal Amount { get; set; }

    public string UnitOfMeasurement { get; set; } = null!;
}
