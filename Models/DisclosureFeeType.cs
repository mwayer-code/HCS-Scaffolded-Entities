using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class DisclosureFeeType
{
    public int DisclosureFeeTypeId { get; set; }

    public int SortOrder { get; set; }

    public decimal FeeAmount { get; set; }

    public string FeeDescription { get; set; } = null!;

    public string? Comments { get; set; }

    public DateOnly EffectiveDate { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public virtual ICollection<DisclosureFee> DisclosureFees { get; set; } = new List<DisclosureFee>();
}
