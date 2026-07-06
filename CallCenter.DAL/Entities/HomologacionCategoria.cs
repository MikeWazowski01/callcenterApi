using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class HomologacionCategoria
    {

        [Key]
        public int IdHomologacionCategoria { get; set; }
        public string Codigo { get; set; }
    }
}
