using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class RequestedItem
{
    public int RequestedItemId { get; set; }

    public int DocumentRequestedId { get; set; }

    public string ItemStatusId { get; set; } = null!;

    public bool? IsDisclosed { get; set; }

    public string? Comments { get; set; }

    public int? RequestId { get; set; }

    public virtual DocumentRequested DocumentRequested { get; set; } = null!;

    public virtual ItemStatus ItemStatus { get; set; } = null!;

    public virtual Request? Request { get; set; }
}
