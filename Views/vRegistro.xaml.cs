namespace jmedrandas3taller3.Views;

using System.Text.RegularExpressions;
public partial class vRegistro : ContentPage
{ // Variables globales para guardar los contactos
    public static List<string> TiposIdentificacion = new List<string>();
    public static List<string> NumerosIdentificacion = new List<string>();
    public static List<string> NombresLista = new List<string>();
    public static List<string> ApellidosLista = new List<string>();
    public static List<DateTime> FechasNacimiento = new List<DateTime>();
    public static List<string> Correos = new List<string>();
    public static List<decimal> Salarios = new List<decimal>();

    public vRegistro()
    {
        InitializeComponent();
    }
    private void OnTextChangedLetras(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;
        string nuevoTexto = "";

        foreach (char c in entry.Text)
        {
            if (char.IsLetter(c) || c == ' ' || c == 'ñ' || c == 'Ñ' ||
                c == 'á' || c == 'é' || c == 'í' || c == 'ó' || c == 'ú' ||
                c == 'Á' || c == 'É' || c == 'Í' || c == 'Ó' || c == 'Ú')
            {
                nuevoTexto += c;
            }
        }

        if (entry.Text != nuevoTexto)
        {
            entry.Text = nuevoTexto;
        }
    }

    // Validar SOLO NÚMEROS en identificación (cuando es Cédula o RUC)
    private void OnTextChangedNumerico(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;

        if (pkTipoIdentificacion.SelectedIndex == -1) return;

        string tipo = pkTipoIdentificacion.SelectedItem.ToString();

        if (tipo == "Cédula (CI)" || tipo == "RUC")
        {
            string soloNumeros = "";

            foreach (char c in entry.Text)
            {
                if (char.IsDigit(c))
                {
                    soloNumeros += c;
                }
            }

            int maxLength = (tipo == "Cédula (CI)") ? 10 : 13;
            if (soloNumeros.Length > maxLength)
            {
                soloNumeros = soloNumeros.Substring(0, maxLength);
            }

            if (entry.Text != soloNumeros)
            {
                entry.Text = soloNumeros;
            }
        }
    }

    // Validar SOLO NÚMEROS y un punto en salario
    private void OnTextChangedSalario(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;
        string nuevoTexto = "";
        bool puntoUsado = false;

        foreach (char c in entry.Text)
        {
            if (char.IsDigit(c))
            {
                nuevoTexto += c;
            }
            else if (c == '.' && !puntoUsado)
            {
                nuevoTexto += c;
                puntoUsado = true;
            }
        }

        if (entry.Text != nuevoTexto)
        {
            entry.Text = nuevoTexto;
        }
    }
    private async void btnGuardar_Clicked(object sender, EventArgs e)
    {
        if (pkTipoIdentificacion.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Seleccione un tipo de identificación", "OK");
            return;
        }

        string tipo = pkTipoIdentificacion.SelectedItem.ToString();
        string numero = txtNumeroIdentificacion.Text;

        if (tipo == "Cédula (CI)" && numero.Length != 10)
        {
            await DisplayAlert("Error", "La cédula debe tener 10 dígitos", "OK");
            return;
        }

        if (tipo == "RUC" && numero.Length != 13)
        {
            await DisplayAlert("Error", "El RUC debe tener 13 dígitos", "OK");
            return;
        }

        if (tipo == "Pasaporte" && string.IsNullOrWhiteSpace(numero))
        {
            await DisplayAlert("Error", "Ingrese el número de pasaporte", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtNombres.Text))
        {
            await DisplayAlert("Error", "Ingrese los nombres", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtApellidos.Text))
        {
            await DisplayAlert("Error", "Ingrese los apellidos", "OK");
            return;
        }

        if (!Regex.IsMatch(txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            await DisplayAlert("Error", "Ingrese un correo válido", "OK");
            return;
        }

        if (!decimal.TryParse(txtSalario.Text, out decimal salario) || salario <= 0)
        {
            await DisplayAlert("Error", "Ingrese un salario válido", "OK");
            return;
        }

        TiposIdentificacion.Add(tipo);
        NumerosIdentificacion.Add(numero);
        NombresLista.Add(txtNombres.Text);
        ApellidosLista.Add(txtApellidos.Text);
        FechasNacimiento.Add(dpFechaNacimiento.Date.Value);
        Correos.Add(txtCorreo.Text);
        Salarios.Add(salario);

        await DisplayAlert("Éxito", "Contacto guardado", "OK");
        LimpiarCampos();
    }
    private void LimpiarCampos()
    {
        pkTipoIdentificacion.SelectedIndex = -1;
        txtNumeroIdentificacion.Text = "";
        txtNombres.Text = "";
        txtApellidos.Text = "";
        txtCorreo.Text = "";
        txtSalario.Text = "";
    }
    private async void btnVerContactos_Clicked(object sender, EventArgs e)
    {
        if (NombresLista.Count == 0)
        {
            await DisplayAlert("Info", "No hay contactos guardados", "OK");
            return;
        }

        await Navigation.PushAsync(new vDetalle());
    }
}
