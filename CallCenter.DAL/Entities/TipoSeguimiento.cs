using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class TipoSeguimiento
    {
        [Key]
        public int IdTipoSeguimiento { get; set; }
        public string Descripcion { get; set; }
    }
}
