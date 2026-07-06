using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Localidades
    {
        [Key]
        public string TABARCOD { get; set; }
        public string TABARNOM { get; set; }
    }
}
