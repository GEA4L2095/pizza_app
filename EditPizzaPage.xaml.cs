using PizzaApp.Models;

namespace PizzaApp;

public partial class EditPizzaPage : ContentPage
{
    private readonly Pizza _pizza;
    private string _imagePath;

    public EditPizzaPage(Pizza pizza)
    {
        InitializeComponent();
        _pizza = pizza;

        if (_pizza != null)
        {
            NameEntry.Text = _pizza.Name;
            DescriptionEntry.Text = _pizza.Description;
            PriceEntry.Text = _pizza.Price.ToString();

            if (!string.IsNullOrEmpty(_pizza.ImagePath))
            {
                PizzaImage.Source = ImageSource.FromFile(_pizza.ImagePath);
                _imagePath = _pizza.ImagePath;
            }
        }
    }

    private async void OnPickImageClicked(object sender, EventArgs e)
    {
        var result = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "Выберите фото пиццы",
            FileTypes = FilePickerFileType.Images
        });

        if (result == null)
            return;

        _imagePath = result.FullPath;
        PizzaImage.Source = ImageSource.FromFile(_imagePath);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(PriceEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите название и цену", "OK");
            return;
        }

        if (!decimal.TryParse(PriceEntry.Text, out decimal price))
        {
            await DisplayAlert("Ошибка", "Цена должна быть числом", "OK");
            return;
        }

        if (_pizza == null)
        {
            AppState.Database.AddPizza(new Pizza
            {
                Name = NameEntry.Text,
                Description = DescriptionEntry.Text,
                Price = price,
                ImagePath = _imagePath
            });
        }
        else
        {
            _pizza.Name = NameEntry.Text;
            _pizza.Description = DescriptionEntry.Text;
            _pizza.Price = price;
            _pizza.ImagePath = _imagePath;

            AppState.Database.UpdatePizza(_pizza);
        }

        await Navigation.PopAsync();
    }
}
