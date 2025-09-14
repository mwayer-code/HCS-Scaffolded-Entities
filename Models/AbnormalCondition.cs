using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class AbnormalCondition
{
    public byte AbnormalConditionId { get; set; }

    public string AbnormalConditionName { get; set; } = null!;

    public string? AbnormalConditionDescription { get; set; }

    public virtual ICollection<Newborn> Newborns { get; set; } = new List<Newborn>();
}
