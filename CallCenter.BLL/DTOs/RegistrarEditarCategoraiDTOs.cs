using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class RegistrarEditarCategoraiDTOs
    {
        public int IdCategoria { get; set; }
        public string Codigo { get; set; }

        public bool Activo { get; set; }
    }
}
