using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class Tabla_VacacionesJefe
    {
        public string ID { get; set; }
        public string NombreSolicitante { get; set; }
        public string FechaInicio { get; set; }
        public string FechaTermino { get; set; }
        public string Dias { get; set; }
        public string StatusV { get; set; }

    }

}