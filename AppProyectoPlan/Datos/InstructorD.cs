using AppProyectoPlan.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppProyectoPlan.Datos
{
    public class InstructorD
    {
        public Instructor MtObtenerInstructorD(Instructor oInstructor)
        {
            Instructor oInstru = null;
            using (SqlConnection con = ConexionDB.MtAbrirConexion())
            {
                con.Open();
                string consulta = "SP_ObtenerInstructor";
                using (SqlCommand cmd = new SqlCommand(consulta, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", oInstructor.Correo);
                    cmd.Parameters.AddWithValue("@Password", oInstructor.InstructorPassword);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            oInstru = new Instructor()
                            {
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                InstructorPassword = dr["PasswordUser"].ToString()
                            };
                        }
                    }
                }
                return oInstru;
            }
        }
    }

}