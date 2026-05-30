using System;
using System.Collections.Generic;

namespace MyTry.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public int? BootTypeId { get; set; }

    public string? UnitOfMeasurement { get; set; }

    public int? Price { get; set; }

    public int? SellerId { get; set; }

    public int? CreatorId { get; set; }

    public int? CategoryId { get; set; }

    public int? Discount { get; set; }

    public int? CountOnStorage { get; set; }

    public string? Discription { get; set; }

    public virtual BootType? BootType { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Creator? Creator { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Seller? Seller { get; set; }
}
