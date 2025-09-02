using System.Xml.Linq;
using Logica;
using MySqlX.XDevAPI;

namespace parqueadero
{
    public partial class Form1 : Form
    {
        PersonaController controller;
        public Form1()
        {
            controller = new PersonaController();
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string telefono = tbTelefono.Text;
            string documento = tbDocumento.Text;

            string resultado = controller.GuardarDatos(nombre, documento, telefono);

            MessageBox.Show(resultado);
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            var listaPersonas = controller.VerPersonas();

            string resultado = "";

            foreach (var persona in listaPersonas)
            {
                resultado += "Nombre: " + persona.Nombre + " Documento: " + persona.Documento + " Telefono: " + persona.Telefono + Environment.NewLine;
            }

            MessageBox.Show(resultado);
        }
    }
}
