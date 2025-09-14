using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class PaymentType
{
    public byte PaymentTypeId { get; set; }

    public string PaymentType1 { get; set; } = null!;

    public virtual ICollection<DisclosurePayment> DisclosurePayments { get; set; } = new List<DisclosurePayment>();
}
