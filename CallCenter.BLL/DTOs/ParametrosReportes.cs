using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class ParametrosReportesEstadoPrioridadDTOs
    {

        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public int Prioridad { get; set; }
        public int Estatus { get; set; }
    }
}
