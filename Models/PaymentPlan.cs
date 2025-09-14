using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class PaymentPlan
{
    public int PaymentPlanId { get; set; }

    public string WiPopCode { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime LastModified { get; set; }
}
