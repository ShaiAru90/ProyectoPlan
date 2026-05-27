using AppProyectoPlan.Datos;
using AppProyectoPlan.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppProyectoPlan.Logica
{
    public class InstructorL
    {
        public Instructor MtObtenerInstructor(Instructor oInstructor)
        {
            InstructorD oInstructorD = new InstructorD();
            Instructor oInstru = oInstructorD.MtObtenerInstructorD(oInstructor);
            return oInstru;
        }
    }
}