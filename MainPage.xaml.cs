using PizzaApp.Data;

namespace PizzaApp;

public partial class MainPage : ContentPage
{
    private readonly AppDatabase _database;

    public MainPage(AppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    private void OnLoginClicked(object sender, EventArgs e)
    {
        ResultLabel.TextColor = Colors.Red;

        string email = EmailEntry.Text?.Trim();
        string password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ResultLabel.Text = "Введите Email и пароль";
            return;
        }

        var user = _database.GetUserByEmailAndPassword(email, password);

        if (user == null)
        {
            ResultLabel.Text = "Неверный Email или пароль";
            return;
        }

        ResultLabel.TextColor = Colors.Green;
        ResultLabel.Text = $"Добро пожаловать, {user.Name}!";
    }
}
