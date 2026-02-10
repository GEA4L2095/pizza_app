using PizzaApp.Data;

namespace PizzaApp;

public partial class StartPage : ContentPage
{
    private readonly AppDatabase _database;

    public StartPage(AppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage(_database));
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage(_database));
    }
}