using System;
using System.Collections.Generic;

namespace MyTry.Models;

public partial class Creator
{
    public int CreatorId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
