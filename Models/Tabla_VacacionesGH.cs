using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class Tabla_VacacionesGH
    {
        public string NumEmpleado { get; set; }
        public string ID { get; set; }
        public string Nombre { get; set; }
        public string FechaInicio { get; set; }
        public string FechaTermino { get; set; }
        public string Dias { get; set; }
        public string FoNomina { get; set; }
        public string StatusV { get; set; }
        public string Sucursal { get; set; }
        public string Comentarios { get; set; }
    }
}