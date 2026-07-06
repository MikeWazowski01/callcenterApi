using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class AsignacionIncidenciaEnviada
    {
        [Key]
        public int IdAsignacionEnviada { get; set; }
        public int IdAsignacionIncidencia { get; set; }
        public string Estado { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string MensajeError { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistro { get; set; }
        public DateTime FechaEdicion { get; set; }
        public int UsuarioEdicion { get; set; }
    }
}
