using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class AgenteResponsable
    {
        [Key]
        public string IdResponsable { get; set; }
        public string NombreResponsable { get; set; }
        public bool Activo { get; set; }
        public string Email { get; set; }
        /*public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistro { get; set; }
        public DateTime FechaEdicion { get; set; }
        public int UsuarioEdicion { get; set; }*/
    }
}
