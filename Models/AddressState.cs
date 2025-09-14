using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class AddressState
{
    public int StateId { get; set; }

    public string StateName { get; set; } = null!;

    public string StateAbbreviation { get; set; } = null!;

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
}
