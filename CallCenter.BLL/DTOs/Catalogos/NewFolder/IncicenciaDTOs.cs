using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs.Catalogos.NewFolder
{
    public class IncicenciaDTOs
    {
        public int IdIncidencia { get; set; }
        public string Folio { get; set; }
        public int IdCliente { get; set; }
        public int IdPersona { get; set; }
        public bool EsCliente { get; set; }
        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Curp { get; set; }
        public string INE { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Grupo { get; set; }
        public int IdSucursal { get; set; }
        public string Direccion { get; set; }
        public int IdCategoria { get; set; }
        public int IdPrioridad { get; set; }
        public int IdAsignadoA { get; set; }
        public int IdEstatus { get; set; }
        public DateTime FechaInicio { get; set; }
        public string HoraInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string HoraFin { get; set; }
        public string Incidencia { get; set; }
    }
}
