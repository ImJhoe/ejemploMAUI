using AppProductos.Data;
using AppProductos.Models;


namespace AppProductos.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var nombre = entryUsuario.Text?.Trim();
        var password = entryPassword.Text;

        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(password))
        {
            lblMensaje.Text = "Ingrese usuario y contraseña.";
            return;
        }

        var db = App.Services.GetService<AppDatabase>();
        var usuario = await db.GetUsuarioPorNombreAsync(nombre);

        if (usuario != null && usuario.Password == password)
        {
            lblMensaje.Text = string.Empty;
            // Redirigir a formulario de agregar producto
            await Navigation.PushAsync(new AgregarProductoPage());
        }
        else
        {
            lblMensaje.Text = "Credenciales incorrectas.";
        }

    }
}