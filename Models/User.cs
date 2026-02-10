using SQLite;

namespace PizzaApp.Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Name { get; set; }

    [NotNull, Unique]
    public string Email { get; set; }

    [NotNull]
    public string Password { get; set; }

    public string Phone { get; set; }

    public string Address { get; set; }

    // 👑 РОЛЬ
    public bool IsAdmin { get; set; }
}
