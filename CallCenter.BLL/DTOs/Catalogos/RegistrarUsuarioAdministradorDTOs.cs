using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs.Catalogos
{
    public class RegistrarUsuarioAdministradorDTOs
    {
        public RegistrarUsuarioAdministradorDTOs(string usuario)
        {
            if(!string.IsNullOrEmpty(usuario) && !string.IsNullOrWhiteSpace(usuario))
                this.Usuario = usuario.ToLower();
        }

        [RegularExpression("[a-zA-Z0-9!#$%&'*_+-]([\\.]?[a-zA-Z0-9!#$%&'*_+-])+@[a-zA-Z!#$%&'*_+-]+(\\.[a-zA-Z!#$%&'*_+-]{2,4}){1,2}"), Required, StringLength(100)]
        public string Email { get; set; }
        [Required, StringLength(200)]
        public string Usuario { get; set; }
        [StringLength(200)]
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public bool Activo { get; set; }
        public int IdRol { get; set; }

        public int IdUsuario { get; set; }

    }
}
