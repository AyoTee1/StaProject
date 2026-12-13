namespace StaProject.Models;

public class CartItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }
}

public class CartRequest
{
    public int UserId { get; set; }
    public List<CartItem> Products { get; set; } = [];
}

public class CartProduct
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public double Total { get; set; }
    public double DiscountPercentage { get; set; }
    public double DiscountedPrice { get; set; }
}

public class Cart
{
    public int Id { get; set; }
    public List<CartProduct> Products { get; set; } = new();
    public double Total { get; set; }
    public double DiscountedTotal { get; set; }
    public int UserId { get; set; }
    public int TotalProducts { get; set; }
    public int TotalQuantity { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedOn { get; set; }
}
