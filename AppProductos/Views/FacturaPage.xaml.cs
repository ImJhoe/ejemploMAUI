using AppProductos.Models;

namespace AppProductos.Views;

public partial class FacturaPage : ContentPage
{
    private Producto productoSeleccionado;
    private decimal subtotal;
    private decimal total;

    public FacturaPage(Producto producto)
	{
		InitializeComponent();

        productoSeleccionado = producto;
        MostrarDatosProducto();
    }

    private void MostrarDatosProducto()
    {
        lblNombre.Text = $"Producto: {productoSeleccionado.Nombre}";
        lblDescripcion.Text = $"Descripción: {productoSeleccionado.Descripcion}";
        lblPrecio.Text = $"Precio Unitario: ${productoSeleccionado.Precio:F2}";
        lblStock.Text = $"Stock Disponible: {productoSeleccionado.Stock}";
        imgProducto.Source = ImageSource.FromFile(productoSeleccionado.ImagenPath);
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(entryCantidad.Text, out int cantidad) || cantidad <= 0)
        {
            lblMensaje.TextColor = Colors.Red;
            lblMensaje.Text = "Ingrese una cantidad válida.";
            return;
        }

        if (cantidad > productoSeleccionado.Stock)
        {
            lblMensaje.TextColor = Colors.Red;
            lblMensaje.Text = "Cantidad excede el stock disponible.";
            return;
        }

        subtotal = cantidad * productoSeleccionado.Precio;
        decimal iva = subtotal * 0.12m;
        total = subtotal + iva;

        lblSubtotal.Text = $"Subtotal: ${subtotal:F2}";
        lblTotal.Text = $"Total con IVA (12%): ${total:F2}";

        lblMensaje.Text = "";
    }

    private async void OnConfirmarClicked(object sender, EventArgs e)
    {
        if (total <= 0)
        {
            lblMensaje.TextColor = Colors.Red;
            lblMensaje.Text = "Primero calcule el total.";
            return;
        }

        lblMensaje.TextColor = Colors.Green;
        lblMensaje.Text = "Compra realizada con éxito.";

        await DisplayAlert("Compra exitosa", $"Total: ${total:F2}", "OK");

        await Navigation.PopToRootAsync(); // Regresa al inicio

    }
}