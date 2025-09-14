using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class OrderInfo
{
    public long OrderInfoId { get; set; }

    public long EncounterId { get; set; }

    public int OrderTypeId { get; set; }

    public int OrderingProvider { get; set; }

    public DateTime OrderDate { get; set; }

    public int PriorityId { get; set; }

    public bool? CoAuthorApproved { get; set; }

    public DateTime? ProviderSignedDate { get; set; }

    public string? Notes { get; set; }

    public bool IsOrderComplete { get; set; }

    public DateTime? OrderCompletedDateTime { get; set; }

    public int? OrderCompletedById { get; set; }

    public bool IsVerbalOrder { get; set; }

    public int? AuthenticatingProviderId { get; set; }

    public string? AuthorEsignature { get; set; }

    public string? AuthenticatingProviderEsignature { get; set; }

    public string? AdmittingDiagnosis { get; set; }

    public DateTime? AuthenticatingProviderSignedDate { get; set; }

    public int? OrderedItemChargeId { get; set; }

    public bool? IsFasting { get; set; }

    public byte? HoursFasting { get; set; }

    public string? TestReason { get; set; }

    public int? AuthorId { get; set; }

    public DateTime? AuthorSignedDate { get; set; }

    public string? ProviderEsignature { get; set; }

    public virtual ICollection<AdmitOrder> AdmitOrders { get; set; } = new List<AdmitOrder>();

    public virtual Physician? AuthenticatingProvider { get; set; }

    public virtual Physician? Author { get; set; }

    public virtual Encounter Encounter { get; set; } = null!;

    public virtual Physician? OrderCompletedBy { get; set; }

    public virtual OrderType OrderType { get; set; } = null!;

    public virtual ChargeDefinition? OrderedItemCharge { get; set; }

    public virtual Physician OrderingProviderNavigation { get; set; } = null!;

    public virtual Priority Priority { get; set; } = null!;
}
