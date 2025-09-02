using MySql.Data.MySqlClient;

namespace Datos
{
    public class ConexionBD
    {
        public MySqlConnectionStringBuilder cadenaConexion;

        public ConexionBD() {

            cadenaConexion = new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                Database = "parqueadero",
                UserID = "root",
                Password = ""
            };
        }
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(cadenaConexion.ConnectionString);
        }
    }
}
