using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos.Entities;
using MySql.Data.MySqlClient;

namespace Datos
{
    public class BaseDatos : ConexionBD
    {
        List<PersonaEntity> listaPer;

        public BaseDatos() { 
            listaPer = new List<PersonaEntity>();
        }

        private void IniciarBaseDatos()
        {
            string cadenaServidor = $"server={cadenaConexion.Server} ; user={cadenaConexion.UserID}; password={cadenaConexion.Password};";
            using (MySqlConnection conn = new MySqlConnection(cadenaServidor)) { 
                conn.Open();
                MySqlCommand cmd = conn.CreateCommand();

                cmd.CommandText = "CREATE DATABASE IF NOT EXISTS parqueadero;";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "USE parqueadero;";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS personas(
                    id int primary key auto_increment,
                    nombre varchar(50),
                    telefono varchar(11),
                    documento varchar(20)                    
                                        );";
                cmd.ExecuteNonQuery();
            }
        }

        public string GuardarDatos(string nombre, string telefono, string documento)
        {
            string resul = "";

            MySqlConnection connection = new MySqlConnection(cadenaConexion.ConnectionString);
            connection.Open();

            MySqlCommand cmd = connection.CreateCommand();

            cmd.CommandText = "INSERT INTO personas (Nombre,Telefono,Documento) VALUES ('" + nombre + "','" + telefono + "','" + documento + "')";

            int numFila = cmd.ExecuteNonQuery();

            if (numFila > 0) {
                resul = "Guardado";
            }
            else
            {
                resul = "No se guardo";
            }

            connection.Close();

            return resul;
        }

        public List<PersonaEntity> VerPerona()
        {
            listaPer = new List<PersonaEntity>();
            MySqlConnection connection = new MySqlConnection(cadenaConexion.ConnectionString);

            connection.Open();

            MySqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM personas";

            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read()) { 
                PersonaEntity persona = new PersonaEntity();

                persona.Id = reader.GetInt32(0);
                persona.Nombre = reader.GetString(1);
                persona.Telefono = reader.GetString(2);
                persona.Documento = reader.GetString(3);

                listaPer.Add(persona);
            }

            return listaPer;
        }
    }
}
