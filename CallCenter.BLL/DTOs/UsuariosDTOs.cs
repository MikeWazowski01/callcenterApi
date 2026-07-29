using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class UsuariosDTOs
    {
        public int IdUsuario  {get;set;}
        public string Usuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estatus { get; set; }

        public int IdRol { get; set; }

    }
}
