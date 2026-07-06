using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Configuraciones
    {
        [Key]
        public int IdConfiguracion { get;set; }
        public string NombreApp { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int Puerto { get; set; }
        public string Smtp { get; set; }
        public string Templae { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistro { get; set; }
        public DateTime FechaEdicion { get; set; }
        public int UsuarioEdito { get; set; }
    }
}
