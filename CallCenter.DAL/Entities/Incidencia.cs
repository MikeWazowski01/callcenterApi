using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Incidencia
    {
        [Key]
        public int IdIncidencia { get; set; }
        public string NoCliente { get; set; }
        public string Persona { get; set; }
        public bool EsCliente { get; set; }
        public string Folio { get; set; }
        public string IncidenciaDetalle { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public int Da { get; set; }
        public string IdResponsable { get; set; }
        public string NombreResponsable { get; set; }
        public string Prioridad { get; set; }
        public int IdPrioridad { get; set; }
        public string Estatus { get; set; }
        public int IdEstatus { get; set; }
        public string Categoria { get; set; }
        public int TotalRegistros { get; set; }
    }
}
