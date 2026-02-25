using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Archivos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void MostrarEstadisticas(string texto)
        {
            int cantidadPalabras = ContarPalabras(texto);
            int cantidadLineas = texto.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            int cantidadCaracteres = texto.Length;

            lblConteo.Text = $"Palabras: {cantidadPalabras}, Líneas: {cantidadLineas}, Caracteres: {cantidadCaracteres}";
        }
        private int ContarPalabraClave(string texto, string palabraClave)
        {
            if (string.IsNullOrWhiteSpace(texto) || string.IsNullOrWhiteSpace(palabraClave))
                return 0;

            return texto.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                        .Count(p => p.Equals(palabraClave, StringComparison.OrdinalIgnoreCase));
        }
        private void btnCargarArchivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Leer el contenido del archivo
                    string contenido = File.ReadAllText(openFileDialog.FileName);

                    // Mostrar contenido en el TextBox
                    txtContenido.Text = contenido;

                    // Mostrar estadísticas completas
                    MostrarEstadisticas(contenido);

                    // Buscar palabra clave ingresada por el usuario
                    string palabraClave = txtPalabraClave.Text;       // <-- aquí
                    int veces = ContarPalabraClave(contenido, palabraClave);  // <-- aquí
                    lblConteo.Text += $", '{palabraClave}' aparece {veces} veces"; // <-- aquí
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer el archivo: " + ex.Message);
                }
            }
        }

        // Función para contar palabras en texto no estructurado
        private int ContarPalabras(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return 0;

            // Separar palabras usando espacios y saltos de línea
            string[] palabras = texto.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return palabras.Length;
        }
    }
}
        