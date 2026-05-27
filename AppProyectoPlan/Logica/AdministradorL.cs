using AppProyectoPlan.Datos;
using AppProyectoPlan.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppProyectoPlan.Logica
{
    public class AdministradorL
    {
        public Administrador MtObtenerAdministrador(Administrador oAdministrador)
        {
            AdministradorD oAdministradorD = new AdministradorD();
            Administrador oAdmin = oAdministradorD.MtObtenerAdministradorD(oAdministrador);
            return oAdmin;
        }
        


    }
}