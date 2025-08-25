using AppProductos.Data;
using AppProductos.Models;
using Microsoft.Extensions.DependencyInjection;
using System;




namespace AppProductos
{
    public partial class App : Application
    {
        

        public static IServiceProvider Services { get; private set; } = null!;
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            Services = serviceProvider;

            AgregarUsuarioAdmin();

            MainPage = new NavigationPage(new Views.LoginPage());
        }

        public static void InitServices(IServiceProvider provider)
        {
            Services = provider;
        }


        private async void AgregarUsuarioAdmin()
        {
            var db = Services.GetService<AppDatabase>();
            var admin = await db.GetUsuarioPorNombreAsync("admin");
            if (admin == null)
            {
                await db.AddUsuarioAsync(new Usuario { Nombre = "admin", Password = "1234" });
            }
        }
    }
}
