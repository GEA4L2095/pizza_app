using SQLite;
using PizzaApp.Models;

namespace PizzaApp.Data;

public class AppDatabase
{
    private readonly SQLiteConnection _connection;

    public AppDatabase(string dbPath)
    {
        _connection = new SQLiteConnection(dbPath);

        _connection.CreateTable<User>();
        _connection.CreateTable<Pizza>();
        _connection.CreateTable<CartItem>();
        _connection.CreateTable<Order>();
        _connection.CreateTable<OrderItem>();
    }

    // ================= USERS =================

    public bool AddUser(User user, out string error)
    {
        error = string.Empty;

        var exists = _connection.Table<User>()
            .Any(u => u.Email == user.Email);

        if (exists)
        {
            error = "Пользователь с таким email уже существует";
            return false;
        }

        _connection.Insert(user);
        return true;
    }

    public User GetUserByEmailAndPassword(string email, string password)
    {
        return _connection.Table<User>()
            .FirstOrDefault(u => u.Email == email && u.Password == password);
    }

    public void UpdateUser(User user)
    {
        _connection.Update(user);
    }

    public List<User> GetUsers()
    {
        return _connection.Table<User>().ToList();
    }

    public void DeleteUser(int userId)
    {
        _connection.Delete<User>(userId);
    }

    // ================= PIZZAS =================

    public List<Pizza> GetPizzas()
    {
        return _connection.Table<Pizza>().ToList();
    }

    public void AddPizza(Pizza pizza)
    {
        _connection.Insert(pizza);
    }

    public void UpdatePizza(Pizza pizza)
    {
        _connection.Update(pizza);
    }

    public void DeletePizza(int pizzaId)
    {
        _connection.Delete<Pizza>(pizzaId);
    }

    // ================= CART =================

    public List<CartItem> GetCart()
    {
        return _connection.Table<CartItem>().ToList();
    }

    public void AddToCart(Pizza pizza)
    {
        var item = _connection.Table<CartItem>()
            .FirstOrDefault(c => c.PizzaId == pizza.Id);

        if (item == null)
        {
            _connection.Insert(new CartItem
            {
                PizzaId = pizza.Id,
                PizzaName = pizza.Name,
                Price = pizza.Price,
                Quantity = 1
            });
        }
        else
        {
            item.Quantity++;
            _connection.Update(item);
        }
    }

    public decimal GetCartTotal()
    {
        return _connection.Table<CartItem>()
            .Sum(i => i.Price * i.Quantity);
    }

    public void ClearCart()
    {
        _connection.DeleteAll<CartItem>();
    }

    // ================= ORDERS =================

    public void CreateOrder()
    {
        var items = GetCart();
        if (!items.Any())
            return;

        var order = new Order
        {
            OrderDate = DateTime.Now,
            TotalPrice = GetCartTotal()
        };

        _connection.Insert(order);

        foreach (var item in items)
        {
            _connection.Insert(new OrderItem
            {
                OrderId = order.Id,
                PizzaName = item.PizzaName,
                Quantity = item.Quantity,
                Price = item.Price
            });
        }

        ClearCart();
    }

    public List<Order> GetOrders()
    {
        return _connection.Table<Order>()
            .OrderByDescending(o => o.OrderDate)
            .ToList();
    }

    public List<OrderItem> GetOrderItems(int orderId)
    {
        return _connection.Table<OrderItem>()
            .Where(i => i.OrderId == orderId)
            .ToList();
    }

    public void DeleteOrder(int orderId)
    {
        _connection.Table<OrderItem>()
            .Delete(i => i.OrderId == orderId);

        _connection.Delete<Order>(orderId);
    }
}
