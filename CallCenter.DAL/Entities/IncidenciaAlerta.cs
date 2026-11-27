using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class IncidenciaAlerta
    {
        [Key]
        public int IdIncidencia { get; set; }
        public string Folio { get; set; }
        public string IncidenciaDetalle { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public string EmailResponsable { get; set; }
        public string NombreResponsable { get; set; }
        public string EmailAgentes { get; set; }
        public string IdMessageEmail { get; set; }
        public string Mensaje { get; set; }
    }


}
