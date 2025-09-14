using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class NoteType
{
    public int NoteTypeId { get; set; }

    public string NoteType1 { get; set; } = null!;

    public DateTime? LastModified { get; set; }

    public virtual ICollection<ProgressNote> ProgressNotes { get; set; } = new List<ProgressNote>();
}
