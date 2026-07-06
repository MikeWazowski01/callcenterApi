using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class ReportesPrioridadEstadoDTOs
    {
        public string Folio { get; set; }
        public string NoCliente { get; set; }
        public string Persona { get; set; }
        public string EsCliente { get; set; }
        public string IncidenciaDetalle { get; set; }
        public string AnalisisOrigen { get; set; }
        public string SolucionAcuerdo { get; set; }
        public string CompromisoMejora { get; set; }
        public string FechaRegistro { get; set; }
        public string FechaLimite { get; set; }
        public int Da { get; set; }
        public int DiasTotalesAtencion { get; set; }
        public string NombreResponsable { get; set; }
        public string Prioridad { get; set; }
        public string Categoria { get; set; }
        public string Estatus { get; set; }
        public string FechaFinalizacion { get; set; }
    }
}
