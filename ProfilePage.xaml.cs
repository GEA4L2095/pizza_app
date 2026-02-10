using PizzaApp.Data;
using PizzaApp.Models;

namespace PizzaApp;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var user = AppState.CurrentUser;
        if (user == null)
            return;

        NameEntry.Text = user.Name;
        PhoneEntry.Text = user.Phone;
        AddressEntry.Text = user.Address;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var user = AppState.CurrentUser;
        if (user == null)
            return;

        user.Name = NameEntry.Text;
        user.Phone = PhoneEntry.Text;
        user.Address = AddressEntry.Text;

        AppState.Database.UpdateUser(user);

        await DisplayAlert("Готово", "Данные сохранены", "OK");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Выход",
            "Выйти из аккаунта?",
            "Да",
            "Нет"
        );

        if (!confirm)
            return;

        AppState.CurrentUser = null;

        Application.Current.MainPage =
            new NavigationPage(
                new StartPage(AppState.Database)
            );
    }
}
