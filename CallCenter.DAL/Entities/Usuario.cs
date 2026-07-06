using CallCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }
        public string Login { get; set; }
        public byte[] Password { get; set; }
        public byte[] recoveryCode { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public bool Activo { get; set; }
        public bool PaswordValidado { get; set; }
        public byte[]? Avatar { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistro { get; set; }
        public DateTime FechaEdicion { get; set; }
        public int UsuarioEdicion { get; set; }
        [NotMapped]
        public int TotalRegistros { get; set; }

        public ICollection<UsuarioRol> RolesAsignados { get; set; }
        public ICollection<UsuarioRol> UsuarioRolRegistro { get; set; }
        public ICollection<UsuarioRol> UsuarioRolEdito { get; set; }

        public ICollection<Estatus> UsuarioEstatusRegistro { get; set; }
        public ICollection<Estatus> UsuarioEstatusEdito { get; set; }

        public ICollection<Prioridad> UsuarioPrioridadRegistro { get; set; }
        public ICollection<Prioridad> UsuarioPrioridadEdito { get; set; }

        public ICollection<Categorias> UsuarioCategoriaRegistro { get; set; }
        public ICollection<Categorias> UsuarioCategoriaEdito { get; set; }

        //public ICollection<Agentes> UsuarioAgentesRegistro { get; set; }
       // public ICollection<Agentes> UsuarioAgentesEdito { get; set; }

    }
}
