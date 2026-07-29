using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class HomologacionCategoriaDTOs
    { 
        public int IdHomologacionCategoria { get; set; }

        public int IdLlamadaCategoria { get; set; }
        public int IdCasoCategoria { get; set; }
        public string Codigo { get; set; }
    }
}
