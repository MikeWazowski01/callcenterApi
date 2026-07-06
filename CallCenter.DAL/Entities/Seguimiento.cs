using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Seguimiento
    {
        [Key]
        public int IdSeguimiento { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string Usuario { get; set; }
    }
}
