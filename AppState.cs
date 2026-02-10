using PizzaApp.Data;
using PizzaApp.Models;

namespace PizzaApp;

public static class AppState
{
    public static User CurrentUser { get; set; }
    public static AppDatabase Database { get; set; }
}
