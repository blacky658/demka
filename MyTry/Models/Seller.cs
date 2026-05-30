using System;
using System.Collections.Generic;

namespace MyTry.Models;

public partial class Seller
{
    public int SellerId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
