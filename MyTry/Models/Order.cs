using System;
using System.Collections.Generic;

namespace MyTry.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DeliviryDate { get; set; }

    public int? Code { get; set; }

    public int? UsersId { get; set; }

    public int? PickUpPointId { get; set; }

    public int StatusId { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual PickUpPoint? PickUpPoint { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual User? Users { get; set; }
}
