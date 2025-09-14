using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class ChargeDefinition
{
    public int ChargeId { get; set; }

    public string ShortDescription { get; set; } = null!;

    public string? LongDescription { get; set; }

    public string? ServiceCode { get; set; }

    public int DepartmentId { get; set; }

    public string RevenueCode { get; set; } = null!;

    public decimal ChargeAmount { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DateActivated { get; set; }

    public DateTime? DateDeactivated { get; set; }

    public int? OrderTypeId { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<OrderInfo> OrderInfos { get; set; } = new List<OrderInfo>();

    public virtual OrderType? OrderType { get; set; }

    public virtual RevenueCode RevenueCodeNavigation { get; set; } = null!;
}
