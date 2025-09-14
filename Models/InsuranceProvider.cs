using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class InsuranceProvider
{
    public short InsuranceProviderId { get; set; }

    public string ProviderName { get; set; } = null!;

    public virtual ICollection<PatientInsurance> PatientInsurances { get; set; } = new List<PatientInsurance>();
}
