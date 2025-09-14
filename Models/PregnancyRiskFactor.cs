using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class PregnancyRiskFactor
{
    public byte RiskFactorId { get; set; }

    public string RiskFactorName { get; set; } = null!;

    public string? RiskFactorDescription { get; set; }

    public virtual ICollection<Prenatal> Prenatals { get; set; } = new List<Prenatal>();
}
