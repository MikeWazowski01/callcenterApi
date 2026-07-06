using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class AsignacionIncidencia
    {
        [Key]
        public int IdAsignacionIncidencia { get; set; }
        public int IdIncidencia { get; set; }
        public int IdAgente { get; set; }
    }
}
