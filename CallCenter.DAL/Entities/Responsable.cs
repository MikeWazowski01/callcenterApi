using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Responsable
    {
        [Key]
        public int IdResponsable { get; set; }
        public string NombreResponsable { get; set; }
        public string Puesto { get; set; }
        public string Email { get; set; }
    }
}
