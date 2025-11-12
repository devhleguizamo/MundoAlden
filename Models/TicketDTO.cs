using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class TicketDTO
    {
        public int Id { get; set; }                 // ID
        public string Titulo { get; set; }          // ASUNTO
        public string Descripcion { get; set; }     // SOLICITUD
        public string Cliente { get; set; }         // USUARIO
        public string Estatus { get; set; }         // Texto bruto BD ("ABIERTO")
        public DateTime? FechaInicio { get; set; }  // INICIO (datetime completo)
        public string FechaTexto { get; set; }      // "28/10/2025"
        public string FechaISO { get; set; }        // "2025-10-28" (para filtro <input type="date">)
        public string Sucursal { get; set; }        // SUCURSAL
        public string Area { get; set; }            // Area
        public string Categoria { get; set; }       // Categoria
        public string Clave { get; set; }           // Categoria


    }
}