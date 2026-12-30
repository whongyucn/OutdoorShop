using System;

namespace Ridgeline.ApplicationCore.Entities;

public class ProductVariant : EntityBase
{
    public required string Color { get; set; }
    public required string Size { get; set; }
    public int Stock { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}
