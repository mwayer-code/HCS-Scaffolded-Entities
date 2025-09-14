using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class OrderType
{
    public int OrderTypeId { get; set; }

    public string OrderName { get; set; } = null!;

    public virtual ICollection<ChargeDefinition> ChargeDefinitions { get; set; } = new List<ChargeDefinition>();

    public virtual ICollection<OrderInfo> OrderInfos { get; set; } = new List<OrderInfo>();
}
