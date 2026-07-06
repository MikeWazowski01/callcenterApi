using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class MenusUsuario
    {
        public int IdMenu { get; set; }
        public string NombreMenu { get; set; }
        public string Ruta { get; set; }
        public string Icon { get; set; }
        public int Orden { get; set; }
        public int? IdMenuPadre { get; set; }
        public string Permisos { get; set; }
    }
}
