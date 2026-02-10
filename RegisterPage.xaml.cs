using PizzaApp.Data;
using PizzaApp.Models;
using PizzaApp.Utils;

namespace PizzaApp;

public partial class RegisterPage : ContentPage
{
    private readonly AppDatabase _database;

    public RegisterPage(AppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Ошибка", "Заполните все поля", "OK");
            return;
        }

        var user = new User
        {
            Name = NameEntry.Text,
            Email = EmailEntry.Text,
            Password = PasswordHasher.Hash(PasswordEntry.Text),
            Phone = PhoneEntry.Text,
            Address = AddressEntry.Text,
            IsAdmin = false
        };

        if (!_database.AddUser(user, out string error))
        {
            await DisplayAlert("Ошибка", error, "OK");
            return;
        }

        await DisplayAlert("Успех", "Регистрация завершена", "OK");
        await Navigation.PopAsync();
    }
}
