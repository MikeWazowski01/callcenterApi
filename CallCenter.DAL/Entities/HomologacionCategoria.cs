using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class HomologacionCategoria
    {

        public int IdHomologacionCategoria { get; set; }
        public int IdLlamadaCategoria { get; set; }
        public int IdCasoCategoria { get; set; }
        public string Codigo { get; set; }
    }
}
