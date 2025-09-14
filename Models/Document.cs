using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class Document
{
    public int DocumentId { get; set; }

    public string FileName { get; set; } = null!;

    public byte DocumentTypeId { get; set; }

    public string FileType { get; set; } = null!;

    public byte[] DocumentContent { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime LastModified { get; set; }

    public string? DocumentDescription { get; set; }

    public string? Notes { get; set; }

    public string Mrn { get; set; } = null!;

    public long? EncounterId { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual Encounter? Encounter { get; set; }

    public virtual Patient MrnNavigation { get; set; } = null!;
}
