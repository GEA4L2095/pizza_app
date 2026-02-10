using SQLite;

namespace PizzaApp.Models;

[Table("OrderItems")]
public class OrderItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string PizzaName { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}
