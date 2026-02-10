using PizzaApp.Data;
using PizzaApp.Models;
using PizzaApp.Utils;

namespace PizzaApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "pizza.db"
        );

        var database = new AppDatabase(dbPath);
        AppState.Database = database;

        CreateAdminIfNotExists(database);

        MainPage = new NavigationPage(
            new StartPage(database)
        );
    }

    private void CreateAdminIfNotExists(AppDatabase database)
    {
        var adminEmail = "admin@pizza.local";
        var adminPassword = "Admin12345";

        var admin = database.GetUserByEmailAndPassword(
            adminEmail,
            PasswordHasher.Hash(adminPassword)
        );

        if (admin != null)
            return;

        database.AddUser(new User
        {
            Name = "Администратор",
            Email = adminEmail,
            Password = PasswordHasher.Hash(adminPassword),
            Phone = "0000000000",
            Address = "Админская",
            IsAdmin = true
        }, out _);
    }
}
