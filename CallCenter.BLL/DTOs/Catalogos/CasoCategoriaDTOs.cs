using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs.Catalogos
{
    public class CasoCategoriaDTOs
    {
        public int IdCasoCategoria { get; set; }
        public int IdLlamadaCategoria { get; set; }
        //public int IdTipoHomologacionCategoria { get; set; }
        //public int IdHomologacionCategoria { get; set; }
        public string Codigo { get; set; }
    }
}
