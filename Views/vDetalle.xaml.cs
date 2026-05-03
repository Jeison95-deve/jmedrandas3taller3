namespace jmedrandas3taller3.Views;

using System.Text;
public partial class vDetalle : ContentPage
{
	public vDetalle()
	{
		InitializeComponent();
        MostrarUltimoContacto();
    }
    private void MostrarUltimoContacto()
    {
        // Verificar que hay contactos guardados
        if (vRegistro.NombresLista.Count > 0)
        {
            int ultimoIndice = vRegistro.NombresLista.Count - 1;

            // MoslblTipo.Text = vRegistro.TiposIdentificacion[ultimoIndice];
            lblTipo.Text = vRegistro.TiposIdentificacion[ultimoIndice];
            lblNumero.Text = vRegistro.NumerosIdentificacion[ultimoIndice];
            lblNombres.Text = vRegistro.NombresLista[ultimoIndice];
            lblApellidos.Text = vRegistro.ApellidosLista[ultimoIndice];
            lblFecha.Text = vRegistro.FechasNacimiento[ultimoIndice].ToString("dd/MM/yyyy");
            lblCorreo.Text = vRegistro.Correos[ultimoIndice];

            // Mostrar salario con formato
            decimal salario = vRegistro.Salarios[ultimoIndice];
            lblSalario.Text = $"${salario:N2}";

            // Calcular y mostrar aporte IESS (9.45%)
            decimal aporte = salario * 0.0945m;
            lblAporte.Text = $"${aporte:N2}";
        }
        else
        {
            // Si no hay contactos, mostrar mensaje
            lblTipo.Text = "No hay contactos";
            lblNumero.Text = "---";
            lblNombres.Text = "---";
            lblApellidos.Text = "---";
            lblFecha.Text = "---";
            lblCorreo.Text = "---";
            lblSalario.Text = "---";
            lblAporte.Text = "---";
        }
    }

    private async void btnExportar_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Verificar que hay contactos
            if (vRegistro.NombresLista.Count == 0)
            {
                await DisplayAlert("Error", "No hay contactos para exportar", "OK");
                return;
            }

            int ultimoIndice = vRegistro.NombresLista.Count - 1;

            // Crear nombre del archivo
            string nombreArchivo = $"Contacto_{vRegistro.NombresLista[ultimoIndice]}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string rutaArchivo = Path.Combine(FileSystem.AppDataDirectory, nombreArchivo);

            // Crear contenido del archivo
            StringBuilder contenido = new StringBuilder();
            contenido.AppendLine("╔════════════════════════════════════════╗");
            contenido.AppendLine("║        DATOS DEL CONTACTO              ║");
            contenido.AppendLine("╚════════════════════════════════════════╝");
            contenido.AppendLine();
            contenido.AppendLine($"Tipo Identificación:  {vRegistro.TiposIdentificacion[ultimoIndice]}");
            contenido.AppendLine($"Número Identificación: {vRegistro.NumerosIdentificacion[ultimoIndice]}");
            contenido.AppendLine($"Nombres:              {vRegistro.NombresLista[ultimoIndice]}");
            contenido.AppendLine($"Apellidos:            {vRegistro.ApellidosLista[ultimoIndice]}");
            contenido.AppendLine($"Fecha Nacimiento:     {vRegistro.FechasNacimiento[ultimoIndice]:dd/MM/yyyy}");
            contenido.AppendLine($"Correo:               {vRegistro.Correos[ultimoIndice]}");
            contenido.AppendLine($"Salario:              ${vRegistro.Salarios[ultimoIndice]:N2}");

            decimal aporte = vRegistro.Salarios[ultimoIndice] * 0.0945m;
            contenido.AppendLine($"Aporte IESS (9.45%):   ${aporte:N2}");
            contenido.AppendLine();
            contenido.AppendLine("╔════════════════════════════════════════╗");
            contenido.AppendLine($"Archivo generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            contenido.AppendLine("╚════════════════════════════════════════╝");

            // Guardar archivo
            File.WriteAllText(rutaArchivo, contenido.ToString());

            // Mostrar mensaje de éxito
            bool compartir = await DisplayAlert("Éxito",
                $"Archivo guardado en:\n{rutaArchivo}\n\n¿Deseas compartir el archivo?",
                "Compartir", "Cerrar");

            if (compartir)
            {
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Compartir contacto",
                    File = new ShareFile(rutaArchivo)
                });
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo exportar: {ex.Message}", "OK");
        }
    }
    private async void btnVerTxt_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Buscar el archivo TXT más reciente
            var carpeta = FileSystem.AppDataDirectory;
            var archivos = Directory.GetFiles(carpeta, "Contacto_*.txt");

            if (archivos.Length == 0)
            {
                await DisplayAlert("Info", "No hay archivos TXT guardados", "OK");
                return;
            }

            // Obtener el archivo más reciente
            var archivoReciente = archivos.OrderByDescending(f => File.GetCreationTime(f)).First();
            string contenido = File.ReadAllText(archivoReciente);

            // Mostrar en una ventana
            await DisplayAlert("CONTENIDO DEL ARCHIVO", contenido, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
    private async void btnVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
