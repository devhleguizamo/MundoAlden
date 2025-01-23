using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class Tabla_asistenciaControlCORPO
    {
        public string ID { get; set; }
        public string NUM_EMPLEADO { get; set; }
        public string NOMBRE { get; set; }
        public string FECHA { get; set; }
        public string ENTRADA { get; set; }
        public string SALIDA { get; set; }
        public string ESTATUS { get; set; }
        public string fechaTermino { get; set; }
        public string fechaInicio { get; set; }
        public string JUSTIFICACION { get; set; }
        public string HORAS_TRABAJADAS { get; set; }
    }
}