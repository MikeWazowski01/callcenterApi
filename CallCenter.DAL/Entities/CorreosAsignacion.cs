using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class CorreosAsignacion
    {
        [Key]
        public int IdIncidencia { get; set; }
        public string Folio { get; set; }
        public int IdAsignacionEnviada { get; set; }
        public int IdAsignacionIncidencia { get; set; }
        public string Email { get; set; }
    }
}
