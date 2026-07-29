using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Usuarios
    {
        [Key]
        public int IdUsuario { get; set; }
        public string Login { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public int IdRol { get; set; }
        public int TotalRegistros { get; set; }
    }
}
