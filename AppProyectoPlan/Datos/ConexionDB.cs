using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppProyectoPlan.Datos
{
    public class ConexionDB
    {
        private static readonly string cadena = System.Configuration.ConfigurationManager.ConnectionStrings["conexionDB"].ConnectionString;
        public static SqlConnection MtAbrirConexion()
        {
            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new Exception("No se encuenta la cadena de conexion");
            }
            return new SqlConnection(cadena);
        }

    }
}