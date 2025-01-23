using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class Tabla_InventarioMoni
    {

        public string ID { get; set; }
        public string Nomenclatura { get; set; }
        public string E_Estado { get; set; }
        public string E_Tipo { get; set; }
        public string Agencia { get; set; }
        public string E_Marca { get; set; }
        public string E_Serie { get; set; }
        public string E_Modelo { get; set; }
        public string U_Correo { get; set; }
        public string U_Nombre { get; set; }
        public string U_Usuario { get; set; }
        public string Departamento { get; set; }
        public string Puesto { get; set; }
        public string Observaciones { get; set; }
        public string Proveedor { get; set; }
        public string FechaCompra { get; set; }
        public string NumFactura { get; set; }
        public string Costo { get; set; }
        public string NombreArchivo { get; set; }
        public string ArchivoPDF { get; set; }
        public string FechaSubida { get; set; }
        public string Extension { get; set; }
    }
}