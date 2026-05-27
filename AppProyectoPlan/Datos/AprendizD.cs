using AppProyectoPlan.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppProyectoPlan.Datos
{
    public class AprendizD
    {
        public Aprendiz MtObtenerAprendizD(Aprendiz oAprendiz)
        {
            Aprendiz oApren = null;
            using (SqlConnection con = ConexionDB.MtAbrirConexion())
            {
                con.Open();
                string consulta = "SP_ObtenerAprendiz";
                using (SqlCommand cmd = new SqlCommand(consulta, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", oAprendiz.Correo);
                    cmd.Parameters.AddWithValue("@Password", oAprendiz.AprendizPassword);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            oApren = new Aprendiz()
                            {
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                AprendizPassword = dr["AprendizPassword"].ToString()
                            };
                        }
                    }
                }
                return oApren;
            }
        }
    }
}