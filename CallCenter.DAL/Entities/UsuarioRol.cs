using CallCenter.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class UsuarioRol
    {
        [Key]
        public int IdUsuarioRol { get;set; }
        public int IdUsuario { get;set; }   
        public int IdRol { get;set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistro { get; set; }
        public DateTime FechaEdicion { get; set; }
        public int UsuarioEdicion { get; set; }

        public Usuario Usuario { get; set;}
        public Roles Roles { get; set; }
        public Usuario usuarioRegistro { get; set;}
        public Usuario usuarioEdito { get; set; }

    }
}
