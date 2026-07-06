using CallCenter.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class MenuDTOs
    {
        public int IdMenu { get; set; }
        public string NombreMenu { get; set; }
        public string Ruta { get; set; }
        public string Icon { get; set; }
        public int Orden { get; set; }
        public int? IdMenuPadre { get; set; }
        public string Permisos { get; set; }
        public List<MenuDTOs> SubMenus { get; set; }
        public List<PermisosDTOs> MenuPermisos { get; set; }
    }
}
