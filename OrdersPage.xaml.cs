using PizzaApp.Models;

namespace PizzaApp;

public partial class OrdersPage : ContentPage
{
    public OrdersPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (AppState.Database == null)
            return;

        OrdersList.ItemsSource = null;
        OrdersList.ItemsSource = AppState.Database.GetOrders();
    }

    private async void OnDetailsClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var order = button?.CommandParameter as Order;
        if (order == null)
            return;

        await Navigation.PushAsync(new OrderDetailsPage(order));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (AppState.Database == null)
            return;

        var button = sender as Button;
        var order = button?.CommandParameter as Order;
        if (order == null)
            return;

        bool confirm = await DisplayAlert(
            "Отмена заказа",
            "Вы уверены?",
            "Да",
            "Нет"
        );

        if (!confirm)
            return;

        AppState.Database.DeleteOrder(order.Id);

        OrdersList.ItemsSource = null;
        OrdersList.ItemsSource = AppState.Database.GetOrders();
    }
}
