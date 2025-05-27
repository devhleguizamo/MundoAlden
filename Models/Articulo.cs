using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class Articulo
    {
        public string ID { get; set; }
        public string FechaRegistro { get; set; }
        public string NOMENCLATURA { get; set; }
        public string ESTADO { get; set; }
        public string TIPO { get; set; }
        public string UBICACION { get; set; }
        public string MARCA { get; set; }
        public string SERIE { get; set; }
        public string MODELO { get; set; }
        public string RAM { get; set; }
        public string DISCO_DURO { get; set; }
        public string PROCESADOR { get; set; }
        public string VELPROC { get; set; }
        public string MARCA_IMPRE { get; set; }
        public string NS_IMPRE { get; set; }
        public string MDL_IMPRE { get; set; }
        public string MOUSE { get; set; }
        public string TECLADO { get; set; }
        public string MONITOR1 { get; set; }
        public string NS_MONITOR1 { get; set; }
        public string MONITOR2 { get; set; }
        public string NS_MONITOR2 { get; set; }
        public string MAC_WIFI { get; set; }
        public string MAC_ETHERNET { get; set; }
        public string T_MARCA { get; set; }
        public string T_SERIE { get; set; }
        public string EXTENSION { get; set; }
        public string IP { get; set; }
        public string TipoIP { get; set; }
        public string SOFTWARE { get; set; }
        public string LICENCIA { get; set; }
        public string OFFICE { get; set; }
        public string ANTIVIRUS { get; set; }
        public string CrowdStrike { get; set; }
        public string DMS { get; set; }
        public string CORREO { get; set; }
        public string NOMBRE { get; set; }
        public string USUARIO { get; set; }
        public string DEPARTAMENTO { get; set; }
        public string PUESTO { get; set; }
        public string OBSERVACIONES { get; set; }
        public string COSTO { get; set; }
        public string PROVEEDOR { get; set; }
        public string FechaCompra { get; set; }
        public string NumFactura { get; set; }
        public string ARRENDAMIENTO { get; set; }
        public string ACTIVOF { get; set; }
        public bool TienePDF { get; set; }
        public bool TieneImagen { get; set; }
        public bool TienePDFactura { get; set; }
        public bool IP_TEL { get; set; }




        public string URL_PDF { get; set; }
        public string URL_IMAGEN { get; set; }



        public string ICON { get; set; }
        public string REFERENCIA { get; set; }




        public string NombreCampo { get; set; }
        public string TablaMatriz { get; set; }
        public bool Obligatorio { get; set; }
        public bool ReadOnly { get; set; }
        public string TipoDato { get; set; }


    }
}