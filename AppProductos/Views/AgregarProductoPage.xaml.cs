using AppProductos.Models;
using AppProductos.Data;
using Microsoft.Maui.Media;


namespace AppProductos.Views;

public partial class AgregarProductoPage : ContentPage
{
    private string imagenPath = string.Empty;
    public AgregarProductoPage()
    {
        InitializeComponent();
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entryNombre.Text) ||
           string.IsNullOrWhiteSpace(entryPrecio.Text) ||
           string.IsNullOrWhiteSpace(entryStock.Text))
        {
            lblMensaje.TextColor = Colors.Red;
            lblMensaje.Text = "Por favor, completa los campos requeridos.";
            return;
        }

        var producto = new Producto
        {
            Nombre = entryNombre.Text,
            Descripcion = entryDescripcion.Text ?? "",
            Precio = decimal.Parse(entryPrecio.Text),
            Stock = int.Parse(entryStock.Text),
            ImagenPath = imagenPath
        };

        var db = App.Services.GetService<AppDatabase>();
        await db.AddProductoAsync(producto);

        lblMensaje.TextColor = Colors.Green;
        lblMensaje.Text = "Producto agregado exitosamente.";

        entryNombre.Text = "";
        entryDescripcion.Text = "";
        entryPrecio.Text = "";
        entryStock.Text = "";
        imgProducto.Source = null;
        imagenPath = "";
    }


    private async void OnTomarFotoClicked(object sender, EventArgs e)
    {
        try
        {
            // Verifica permisos
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                await DisplayAlert("Error", "La cámara no está disponible.", "OK");
                return;
            }

            FileResult? photo = await MediaPicker.Default.CapturePhotoAsync();

            if (photo != null)
            {
                string nuevoNombre = $"{Guid.NewGuid()}.jpg";
                string nuevoPath = Path.Combine(FileSystem.AppDataDirectory, nuevoNombre);

                using var stream = await photo.OpenReadAsync();
                using var newStream = File.OpenWrite(nuevoPath);
                await stream.CopyToAsync(newStream);

                imagenPath = nuevoPath;
                imgProducto.Source = ImageSource.FromFile(imagenPath);
            }
            else
            {
                await DisplayAlert("Cancelado", "No se tomó ninguna foto.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo tomar la foto: {ex.Message}", "OK");
        }

    }

    private async void OnListarClicked(object sender, EventArgs e)
    {
    
        await Navigation.PushAsync(new ListaProductosPage());

    }
}
