using System;
using System.Collections.Generic;

namespace MyTry.Models;

public partial class Status
{
    public int StatusId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
