using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class RegistrareEditarPrioridadDTOs
    {
        public int IdPrioridad { get; set; }
        public string Prioridad { get; set; }
        public string Color { get; set; }
        public bool Activo { get; set; }
    }
}
