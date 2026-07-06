using CallCenter.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs.Catalogos
{
    public class CataAgenteResponsableDTOs
    {
        
        public string IdResponsable { get; set; }
        public string NombreResponsable { get; set; }
        public string Email { get; set; }
    }
}
