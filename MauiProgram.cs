using PizzaApp.Data;

namespace PizzaApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "pizza.db3"
        );

        builder.Services.AddSingleton<AppDatabase>(
            s => new AppDatabase(dbPath)
        );

        return builder.Build();
    }
}
