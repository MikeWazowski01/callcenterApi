using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Estados
    {
        [Key]
        public string TADEPCOD { get; set; }
        public string TADEPNOM { get; set; }
    }
}
