using AppProductos.Models;
using AppProductos.Data;



namespace AppProductos.Views;

public partial class ListaProductosPage : ContentPage
{
	public ListaProductosPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var db = App.Services.GetService<AppDatabase>();
        var productos = await db.GetProductosAsync();
        collectionProductos.ItemsSource = productos;
    }
    private async void OnComprarClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var producto = (Producto)button.CommandParameter;

        // Redirigir a vista de factura con el producto seleccionado
        await Navigation.PushAsync(new FacturaPage(producto));

    }
}