using AppProyectoPlan.Datos;
using AppProyectoPlan.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppProyectoPlan.Logica
{
    public class AprendizL
    {
        public Aprendiz MtObtenerAprendiz(Aprendiz oAprendiz)
        {
            AprendizD oAprendizD = new AprendizD();
            Aprendiz oApren = oAprendizD.MtObtenerAprendizD(oAprendiz);
            return oApren;
        }
    }
}