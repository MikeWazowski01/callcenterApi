using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class ClientesDTOs
    {
        public string GFCLINUM { get; set; }
        public string GFCLINOM { get; set; }
        public string GFCLINO1 { get; set; }
        public string GFCLINO2 { get; set; }
        public string GFCLIAP1 { get; set; }
        public string GFCLIAP2 { get; set; }
        public string GFCLITEL { get; set; }
        public string GFCLIDIR { get; set; }
        public string GRUPO { get; set; }
        public string GFCLICUR { get; set; }
        public DateTime GFCLIFNA { get; set; }
        public string GFCLIINE { get; set; }
        public string TAPAINOM { get; set; }
        public string TAPAICOD { get; set; }
        public string TADEPNOM { get; set; }
        public string TADEPCOD { get; set; }
        public string TAMUNNOM { get; set; }
        public string TAMUNCOD { get; set; }
        public string TABARNOM { get; set; }
        public string TABARCOD { get; set; }
        public string SUCURSALGRUP { get; set; }
        public string CICLO { get; set; }
        public string OFICIAL { get; set; }
        public bool INCIDENCIA { get; set; }
    }

    public class ClientesResponse
    {
        public List<ClientesDTOs> Datos { get; set; }
        public int TotalRegistros { get; set; }
    }

}
