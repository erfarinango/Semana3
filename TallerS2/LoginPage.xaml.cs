using System;
using Microsoft.Maui.Controls;

namespace TallerS2;

public partial class LoginPage : ContentPage
{
    string[] usuarios = { "Carlos", "Ana", "Jose" };
    string[] contrasenas = { "carlos123", "ana123", "jose123" };
    public LoginPage()
	{
		InitializeComponent();
	}
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string user = entryUser.Text?.Trim();
        string pass = entryPass.Text?.Trim();

        bool accesoConcedido = false;

        // Validar usuario y contraseña
        for (int i = 0; i < usuarios.Length; i++)
        {
            if (user.Equals(usuarios[i], StringComparison.OrdinalIgnoreCase) &&
                pass == contrasenas[i])
            {
                accesoConcedido = true;
                break;
            }
        }

        if (accesoConcedido)
        {
            lblMensaje.Text = "";

            // Mensaje de bienvenida
            await DisplayAlert("Bienvenido", $"Hola {user}, bienvenido al sistema UISRAEL.", "Continuar");

            // Navegar a la página principal
            //await Navigation.PushAsync(new MainPage(user));
        }
        else
        {
            lblMensaje.Text = "Usuario o contraseña incorrectos.";
        }
    }
}