using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class SeguimientoDTOs
    {
        public int IdSeguimiento { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string Usuario { get; set; }
    }
}
