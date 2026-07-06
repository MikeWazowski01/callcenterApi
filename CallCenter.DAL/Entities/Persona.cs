using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Persona
    {
        [Key]
        public int IdPersona { get; set; }
        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Telefono { get; set; }
        public string Curp { get; set; }
        public string INE { get; set; }
        public string Direccion { get; set; }
        public string Grupo { get; set; }
        public string FechaNacimiento { get; set; }
        public int IdSucursal { get; set; }
    }
}
