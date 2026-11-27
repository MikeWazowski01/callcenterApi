using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class ReenviarEmailDTOs
    {
        public int IdIncidencia { get; set; }
        public int IdAsignacionEnviada { get; set; }

        public string Email { get; set; }

        public int IdTipoEnvio { get; set; }
        public string IdResponsable { get; set; }

        public string IdAgente { get; set; }
        public string Sucursal { get; set; }
        public string Puesto { get; set; }

        public int IdSeguimiento { get; set; }
    }
}
