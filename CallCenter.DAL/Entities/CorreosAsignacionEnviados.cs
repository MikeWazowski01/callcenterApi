using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class CorreosAsignacionEnviados
    {
        [Key]
        public int IdAsginacionIncidencia { get; set; }
        public string Estado { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string MensajeError { get; set; }

    }
}
