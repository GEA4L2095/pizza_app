using PizzaApp.Models;

namespace PizzaApp;

public partial class OrderDetailsPage : ContentPage
{
    private readonly Order _order;

    public OrderDetailsPage(Order order)
    {
        InitializeComponent();
        _order = order;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (AppState.Database == null || _order == null)
            return;

        ItemsList.ItemsSource = AppState.Database.GetOrderItems(_order.Id);
    }
}
