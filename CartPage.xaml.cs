namespace PizzaApp;

public partial class CartPage : ContentPage
{
    public CartPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (AppState.Database == null)
            return;

        CartList.ItemsSource = null;
        CartList.ItemsSource = AppState.Database.GetCart();

        TotalLabel.Text = $"Итого: {AppState.Database.GetCartTotal()} ₽";
    }

    private async void OnCheckoutClicked(object sender, EventArgs e)
    {
        if (AppState.Database == null)
            return;

        AppState.Database.CreateOrder();
        await DisplayAlert("Готово", "Заказ оформлен", "OK");

        // обновляем корзину после оформления
        CartList.ItemsSource = null;
        CartList.ItemsSource = AppState.Database.GetCart();
        TotalLabel.Text = "Итого: 0 ₽";
    }
}
