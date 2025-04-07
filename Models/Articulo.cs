using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class Articulo
    {
        public string ID { get; set; }
        public string NOMENCLATURA { get; set; }
        public string E_Estado { get; set; }
        public string E_Tipo { get; set; }
        public string Agencia { get; set; }
        public string E_Marca { get; set; }
        public string E_Serie { get; set; }
        public string E_Modelo { get; set; }
        public string E_Memoria { get; set; }
        public string E_EDD { get; set; }
        public string E_Proc { get; set; }
        public string E_VelProc { get; set; }
        public string E_Impresora { get; set; }
        public string E_SN_Impresora { get; set; }
        public string E_Modelo_Impresora { get; set; }
        public string E_Monitor { get; set; }
        public string E_Mouse { get; set; }
        public string E_Teclado { get; set; }
        public string T_Extencion { get; set; }
        public string T_Marca { get; set; }
        public string E_IP { get; set; }
        public string E_TIPO_IP { get; set; }
        public string SW_SO { get; set; }
        public string SW_Office { get; set; }
        public string SW_AntiV { get; set; }
        public string SW_DMS { get; set; }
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
        public string ARREND { get; set; }
        public string Num_Int { get; set; }
    }
}