using PizzaApp.Models;

namespace PizzaApp;

public partial class AdminPizzasPage : ContentPage
{
    public AdminPizzasPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (AppState.Database == null)
            return;

        PizzaList.ItemsSource = null;
        PizzaList.ItemsSource = AppState.Database.GetPizzas();
    }

    private async void OnAddPizzaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditPizzaPage(null));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var pizza = (sender as Button)?.CommandParameter as Pizza;
        if (pizza == null)
            return;

        await Navigation.PushAsync(new EditPizzaPage(pizza));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var pizza = (sender as Button)?.CommandParameter as Pizza;
        if (pizza == null)
            return;

        bool confirm = await DisplayAlert(
            "Удаление",
            "Удалить пиццу?",
            "Да",
            "Нет"
        );

        if (!confirm)
            return;

        AppState.Database.DeletePizza(pizza.Id);

        PizzaList.ItemsSource = null;
        PizzaList.ItemsSource = AppState.Database.GetPizzas();
    }
}
