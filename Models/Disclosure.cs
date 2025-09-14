using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class Disclosure
{
    public int DisclosureId { get; set; }

    public int? RequestId { get; set; }

    public int? RequesterId { get; set; }

    public DateOnly? DisclosureDate { get; set; }

    public int? InvoiceNumber { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public bool? IsPaymentRequired { get; set; }

    public string? Comments { get; set; }

    public decimal? InvoiceTotal { get; set; }

    public virtual ICollection<DisclosureFee> DisclosureFees { get; set; } = new List<DisclosureFee>();

    public virtual ICollection<DisclosurePayment> DisclosurePayments { get; set; } = new List<DisclosurePayment>();

    public virtual Request? Request { get; set; }

    public virtual Requester? Requester { get; set; }
}
