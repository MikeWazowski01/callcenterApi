using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Municipios
    {
        [Key]
        public string TAMUNCOD { get; set; }
        public string TAMUNNOM { get; set; }
    }
}
