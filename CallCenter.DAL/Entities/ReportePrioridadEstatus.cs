using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class ReportePrioridadEstatus
    {
        public int Incidencia { get; set; }
        public int Anio { get; set; }
        public string Mes { get; set; }
        public string Dia { get; set; }
        public string FechaCorte { get; set; }
        public string Folio { get; set; }
        public string Nombre { get; set; }
        public string NoCliente { get; set; }
        public string FechaRegistro { get; set; }
        public string FechaLimite { get; set; }
        public string FechaFinalizacion { get; set; }
        public string Estatus { get; set; }
        public string Grupo { get; set; }
        public int Ciclo { get; set; }
        public string Promotor { get; set; }
        public string ZonaFinanciera { get; set; }
        public string Sucursal { get; set; }
        public string TipoProducto { get; set; }
        public string TipoIncidencia { get; set; }
        public string MotivoIncidencia { get; set; }
        public string NombreResponsable { get; set; }
        public int Da { get; set; }
        public int DiasTotalesAtencion { get; set; }
        public int NoReenvio { get; set; }
        public string Satisfaccion { get; set; }
        public string MotivoAtraso { get; set; }
        public string AnalisisOrigen { get; set; }
        public string SolucionAcuerdo { get; set; }
        public string CompromisoMejora { get; set; }
        public string MotivoLlamada { get; set; }
        public string CasoCategorias { get; set; }
        //public string TipoHomologacion { get; set; }
        public string Homologacion { get; set; }
        public string AuditoriaRiesgos { get; set; }
        public string RecibeSeguimiento { get; set; }
        public string MedioContacto { get; set; }
        public string Promociones { get; set; }
    }
}
