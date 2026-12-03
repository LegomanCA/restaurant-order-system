namespace RestaurantOrderSystem.Api.Domain;

// Staff member who can log in
public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;   // never the plain password
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

// A physical table in the restaurant
public class RestaurantTable
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Capacity { get; set; }
}

public class MenuCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<MenuItem> Items { get; set; } = [];
}

public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int CategoryId { get; set; }
    public MenuCategory Category { get; set; } = null!;
}

// One customer order for one table, taken by one waiter
public class Order
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public RestaurantTable Table { get; set; } = null!;
    public int WaiterId { get; set; }
    public User Waiter { get; set; } = null!;
    public OrderStatus Status { get; set; } = OrderStatus.Open;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = [];
    public Bill? Bill { get; set; }                            // exists only after the table is billed
}

// One line of an order, such as "2x Lentil Soup"
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }                     // price copied at order time
    public string? Note { get; set; }
    public OrderItemStatus Status { get; set; } = OrderItemStatus.Pending;
}

public class Bill
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int CashierId { get; set; }
    public User Cashier { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime PaidAtUtc { get; set; } = DateTime.UtcNow;
}