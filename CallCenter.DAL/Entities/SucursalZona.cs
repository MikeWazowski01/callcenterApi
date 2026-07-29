using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class SucursalZona
    {
        [Key]
        public string IdSucursal { get; set; }
        public string Sucursal { get; set; }
        public string ZonaFinanciera { get; set; }
    }
}
