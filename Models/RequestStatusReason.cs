using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class RequestStatusReason
{
    public byte RequestStatusReasonId { get; set; }

    public string RequestStatusReason1 { get; set; } = null!;

    public string? StatusReasonDescription { get; set; }

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();
}
