using SQLite;

namespace PizzaApp.Models;

[Table("Orders")]
public class Order
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalPrice { get; set; }
}
