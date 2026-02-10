using PizzaApp.Models;

namespace PizzaApp;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();

        if (AppState.Database == null)
            return;

        PizzaList.ItemsSource = AppState.Database.GetPizzas();
    }

    private void OnAddToCartClicked(object sender, EventArgs e)
    {
        if (AppState.Database == null)
            return;

        var button = sender as Button;
        var pizza = button?.CommandParameter as Pizza;
        if (pizza == null)
            return;

        AppState.Database.AddToCart(pizza);
        DisplayAlert("Корзина", $"{pizza.Name} добавлена", "OK");
    }
}
