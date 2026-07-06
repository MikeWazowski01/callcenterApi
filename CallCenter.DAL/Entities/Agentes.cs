using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Agentes
    {
        [Key]
        public string IdAgente { get; set; }
        public string NombreAgente { get; set; }
        public string Puesto { get; set; }
        public string Email { get; set; }
        public string Sucursal { get; set; }
        //public bool Activo { get; set; }
        //public DateTime FechaRegistro { get; set; }
        //public int UsuarioRegistro { get; set; }
        //public DateTime FechaEdicion { get; set; }
        //public int UsuarioEdicion { get; set; }

        //public Usuario usuarioRegistro { get; set; }
        //public Usuario usuarioEdito { get; set; }
    }
}
