using AppProyectoPlan.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppProyectoPlan.Datos
{
    public class AdministradorD
    {
        public Administrador MtObtenerAdministradorD(Administrador oAdministrador)
        {
            Administrador oAdmin = null;
            using (SqlConnection con = ConexionDB.MtAbrirConexion())
            {
                con.Open();
                string consulta = "SP_ObtenerAdmin";
                using (SqlCommand cmd = new SqlCommand(consulta, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", oAdministrador.Correo);
                    cmd.Parameters.AddWithValue("@Password", oAdministrador.AdminPassword);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            oAdmin = new Administrador()
                            {
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Correo = dr["Email"].ToString(),
                                AdminPassword = dr["AdminPassword"].ToString()
                            };
                        }
                    }
                }

            }
            return oAdmin;
        }

    }
}
