using System;
using System.Collections.Generic;

namespace MyTry.Models;

public partial class BootType
{
    public int BootTypeId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
