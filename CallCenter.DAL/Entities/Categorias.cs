using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Categorias
    {
        [Key]
        public int IdCategoria { get; set; }
        public string Codigo { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistro { get; set; }
        public DateTime FechaEdicion { get; set; }
        public int UsuarioEdicion { get; set; }
        [NotMapped]
        public int TotalRegistros { get; set; }
        public Usuario usuarioRegistro { get; set; }
        public Usuario usuarioEdito { get; set; }
    }
}
