using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class DocumentType
{
    public byte DocumentTypeId { get; set; }

    public string DocumentTypeName { get; set; } = null!;

    public string DocumentTypeLevel { get; set; } = null!;

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
