namespace jmedrandas3taller3.Views;

public partial class vLogin : ContentPage
{
	public vLogin()
	{
		InitializeComponent();
	}

    private void btnIniciar_Clicked(object sender, EventArgs e)
    {

        if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
               string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            DisplayAlert("Error", "Ingrese usuario y contraseña", "OK");
            return;
        }

        // Validación de credenciales 
        if (txtUsuario.Text == "Jeison" && txtPassword.Text == "123")
        {
            // Abrir ventana de registro
             Navigation.PushAsync(new vRegistro());
            txtUsuario.Text = "";
            txtPassword.Text = "";
        }
        else
        {
             DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
        }
    }
}

 