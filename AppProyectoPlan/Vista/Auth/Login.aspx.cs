using AppProyectoPlan.Logica;
using AppProyectoPlan.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows;

namespace AppProyectoPlan.Vista.Auth
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEmail.Text) && !string.IsNullOrEmpty(txtPassword.Text) && !string.IsNullOrEmpty(ddlRol.Text))
            {
                string rol = ddlRol.Text;
                switch (rol)
                {
                    case "Administrador":
                        Administrador oAdministrador = new Administrador()
                        {
                            Correo = txtEmail.Text,
                            AdminPassword = txtPassword.Text
                        };
                        AdministradorL oAdministradorL = new AdministradorL();
                        Administrador oAdmin = oAdministradorL.MtObtenerAdministrador(oAdministrador);
                        if (oAdmin != null)
                        {
                            MessageBox.Show("Bienvenido Administrador");
                        }
                        else
                        {
                            MessageBox.Show("Credenciales Incorrectas");
                        }
                        break;
                    case "Aprendiz":
                        Aprendiz oAprendiz = new Aprendiz()
                        {
                            Correo = txtEmail.Text,
                            AprendizPassword = txtPassword.Text
                        };
                        AprendizL oAprendizL = new AprendizL();
                        Aprendiz oApren = oAprendizL.MtObtenerAprendiz(oAprendiz);
                        if (oApren != null)
                        {
                            MessageBox.Show("Bienvenido Aprendiz");
                        }
                        else
                        {
                            MessageBox.Show("Credenciales Incorrectas");
                        }
                        break;
                    case "Instructor":
                        Instructor oInstructor = new Instructor()
                        {
                            Correo = txtEmail.Text,
                            InstructorPassword = txtPassword.Text
                        };
                        InstructorL oInstructorL = new InstructorL();
                        Instructor oInstru = oInstructorL.MtObtenerInstructor(oInstructor);
                        if (oInstru != null)
                        {
                            MessageBox.Show("Bienvenido Instructor");
                        }
                        else
                        {
                            MessageBox.Show("Credenciales Incorrectas");
                        }
                        break;
                }

            }
            else
            {
                MessageBox.Show("Faltan Ingresa Credenciales");
            }

        }
    }
}