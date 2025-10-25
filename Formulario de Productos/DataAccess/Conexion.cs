using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formulario_de_Productos.DataAccess
{
    public class Conexion
    {
        private MySqlConnection conectar;

        private string cadenaConexion;


        public Conexio()
        {
            cadenaConexion = "server = localhost;" +
                " port=3306;" +
                "database=;" +
                "user=root;" +
                "password=Flemitad2019!";

            conectar = new MySqlConnection(cadenaConexion);
        }

        public MySqlConnection abrirConexion()
        {
            try
            {
                if (conectar.State == System.Data.ConnectionState.Closed)
                {
                    conectar.Open();
                    Console.WriteLine("Conexion abierta");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error a conectar a la base" + e);

            }
            return conectar;

        }
        public void CerrarConexion()
        {
            try
            {
                if (conectar.State == System.Data.ConnectionState.Open)
                {
                    conectar.Close();
                    Console.WriteLine("🔒 Conexión cerrada correctamente.");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("⚠️ Error al cerrar la conexión: " + e.Message);
            }

        }

    }

}
