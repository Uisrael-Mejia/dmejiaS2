using System.Security.Principal;

namespace dmejiaS2.Views;

public partial class vLogin : ContentPage
{
    string[] usuario = { "Carlos", "Ana", "Jose" };
    string[] contrasena = { "carlos123", "ana123", "jose123" };
    public vLogin()
    {
        InitializeComponent();
    }

    


    private async void btnIniciarSesion_Clicked_1(object sender, EventArgs e)
    {
        try
        {
            string usuarioIngresado = txtUsuario.Text;
            string contraIngresada = txtPassword.Text;

            int index = Array.IndexOf(usuario, usuarioIngresado);

            if (index >= 0 && contrasena[index] == contraIngresada)
            {
               
                await DisplayAlert("Bienvenido", $"Bienvenido {usuarioIngresado}", "OK");

                await Navigation.PushAsync(new vInicio());


            }
            else
            {
                
               await  DisplayAlert("Error", "Usuario o contraseña incorrecta", "OK");
            }

        }
        catch (Exception ex)
        {

            Console.WriteLine("ERROR" + ex.Message);
        }
    }

    
}