using System;
using Microsoft.Maui.Controls;

namespace TallerS2
{
    public partial class MainPage : ContentPage
    {
        string usuarioActual;

        public MainPage(string usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;

            // Mensaje de bienvenida
            DisplayAlert("Bienvenido", $"Usuario conectado: {usuarioActual}", "OK");
        }

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCalcularClicked(object sender, EventArgs e)
        {
            if (pickerEstudiante.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Seleccione un estudiante.", "OK");
                return;
            }

            if (!double.TryParse(entrySeg1.Text, out double seg1) ||
                !double.TryParse(entryExam1.Text, out double exam1) ||
                !double.TryParse(entrySeg2.Text, out double seg2) ||
                !double.TryParse(entryExam2.Text, out double exam2))
            {
                await DisplayAlert("Error", "Ingrese solo valores numéricos.", "OK");
                return;
            }

            if (seg1 < 0 || seg1 > 10 || exam1 < 0 || exam1 > 10 ||
                seg2 < 0 || seg2 > 10 || exam2 < 0 || exam2 > 10)
            {
                await DisplayAlert("Error", "Las notas deben estar entre 0 y 10.", "OK");
                return;
            }

            double notaP1 = (seg1 * 0.3) + (exam1 * 0.2);
            double notaP2 = (seg2 * 0.3) + (exam2 * 0.2);
            double notaFinal = notaP1 + notaP2;

            string estado = notaFinal >= 7 ? "Aprobado" :
                            (notaFinal >= 5 ? "Complementario" : "Reprobado");

            string nombre = pickerEstudiante.SelectedItem.ToString();
            string fecha = pickerFecha.Date.ToString("dd/MM/yyyy");

            await DisplayAlert("Resultados",
                $"Usuario: {usuarioActual}\n" +
                $"Nombre: {nombre}\n" +
                $"Fecha: {fecha}\n" +
                $"Nota Parcial 1: {notaP1:F2}\n" +
                $"Nota Parcial 2: {notaP2:F2}\n" +
                $"Nota Final: {notaFinal:F2}\n" +
                $"Estado: {estado}",
                "OK");
        }
    }
}
