using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class DisclosureFee
{
    public int DisclosureId { get; set; }

    public int DisclosureFeeTypeId { get; set; }

    public int ItemCount { get; set; }

    public decimal PerItemFee { get; set; }

    public virtual Disclosure Disclosure { get; set; } = null!;

    public virtual DisclosureFeeType DisclosureFeeType { get; set; } = null!;
}
