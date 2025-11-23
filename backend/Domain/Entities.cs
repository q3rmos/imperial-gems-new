namespace ImperialGems.Api.Domain
{
    public class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Metal { get; set; } = "";
        public string Color { get; set; } = "";
        public string Gemstone { get; set; } = "";
        public string GemCut { get; set; } = "";
        public decimal GemCarat { get; set; }
        public string Size { get; set; } = "";
        public decimal WeightGr { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string MainImageUrl { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class AppUser
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "customer";
    }

    public class CartItem { public int Id { get; set; } public int UserId { get; set; } public int ProductId { get; set; } public int Qty { get; set; } }
    public class Order { public int Id { get; set; } public int UserId { get; set; } public DateTime CreatedAt { get; set; } = DateTime.UtcNow; public List<OrderItem> Items { get; set; } = new(); }
    public class OrderItem { public int Id { get; set; } public int OrderId { get; set; } public int ProductId { get; set; } public int Quantity { get; set; } public decimal UnitPrice { get; set; } public Order? Order { get; set; } }
}