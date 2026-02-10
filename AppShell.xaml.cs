namespace PizzaApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        if (AppState.CurrentUser.IsAdmin)
            BuildAdminTabs();
        else
            BuildUserTabs();
    }

    private void BuildUserTabs()
    {
        Items.Add(new TabBar
        {
            Items =
            {
                CreateTab("Меню", "pizza.png", typeof(HomePage)),
                CreateTab("Корзина", "cart.png", typeof(CartPage)),
                CreateTab("Заказы", "orders.png", typeof(OrdersPage)),
                CreateTab("Профиль", "user.png", typeof(ProfilePage))
            }
        });
    }

    private void BuildAdminTabs()
    {
        Items.Add(new TabBar
        {
            Items =
            {
                CreateTab("Пиццы", "pizza.png", typeof(AdminPizzasPage)),
                CreateTab("Пользователи", "users.png", typeof(AdminUsersPage)),
                CreateTab("Профиль", "user.png", typeof(ProfilePage))
            }
        });
    }

    private ShellContent CreateTab(string title, string icon, Type pageType)
    {
        return new ShellContent
        {
            Title = title,
            Icon = icon,
            ContentTemplate = new DataTemplate(() =>
                (Page)Activator.CreateInstance(pageType))
        };
    }
}
