using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Oficinas
    {
        [Key]
        public string PAAGECOD { get; set; }
        public string PAAGENOM { get; set; }
        public string PAAGECMA { get; set; }
    }
}
