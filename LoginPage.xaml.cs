using PizzaApp.Data;
using PizzaApp.Utils;

namespace PizzaApp;

public partial class LoginPage : ContentPage
{
    private readonly AppDatabase _database;

    public LoginPage(AppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите email и пароль", "OK");
            return;
        }

        var passwordHash = PasswordHasher.Hash(PasswordEntry.Text);

        var user = _database.GetUserByEmailAndPassword(
            EmailEntry.Text,
            passwordHash
        );

        if (user == null)
        {
            await DisplayAlert("Ошибка", "Неверные данные", "OK");
            return;
        }

        AppState.CurrentUser = user;
        Application.Current.MainPage = new AppShell();
    }
}
