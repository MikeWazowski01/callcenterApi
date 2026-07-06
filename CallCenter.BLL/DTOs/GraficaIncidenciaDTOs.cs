using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class GraficaIncidenciaDTOs
    {
        public DateTime Fecha { get; set; }
        public int Dia { get; set; }
        public string Mes { get; set; }
        public string Estatus { get; set; }
        public int Total { get; set; }

    }
}
