using System.Diagnostics;
using Datos;
using Datos.Entities;

namespace Logica
{
    public class PersonaController
    {
        BaseDatos baseDatos;

        public PersonaController()
        {
            baseDatos = new BaseDatos();
        }

        public string GuardarDatos(string nombre, string documento, string telefono)
        {
            string resultado = "";

            resultado = baseDatos.GuardarDatos(nombre, documento, telefono);

            return resultado;
        }

        public List<PersonaEntity> VerPersonas()
        {
            List<PersonaEntity> listaPersonas = baseDatos.VerPerona();

            return listaPersonas;
        }
    }
}
