using System;
using System.Collections.Generic;

namespace MyTry.Models;

public partial class PickUpPoint
{
    public int PickUpPointId { get; set; }

    public int? Index { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public int? House { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
