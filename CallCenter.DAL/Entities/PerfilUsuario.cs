using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class PerfilUsuario
    {
        public string Usuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public string NewPassword { get; set; }
        public byte[]? Avatar { get; set; }
    }
}
