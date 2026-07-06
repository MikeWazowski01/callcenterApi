using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs.Catalogos
{
    public class CatalagosSIAFIDDTO
    {
        public string TAPAICOD { get; set; }
        public string TAPAINOM { get; set; }
    }

    public class CatalagosEstadoSIAFIDDTO
    {
        public string TADEPCOD { get; set; }
        public string TADEPNOM { get; set; }
    }

    public class CatalagosMunicipioSIAFIDDTO
    {
        public string TAMUNCOD { get; set; }
        public string TAMUNNOM { get; set; }
    }

    public class CatalagosLocalidadSIAFIDDTO
    {
        public string TABARCOD { get; set; }
        public string TABARNOM { get; set; }
    }

    public class CatalagosRolesSIAFIDDTO
    {
        public string TADEPCOD { get; set; }
        public string TADEPNOM { get; set; }
    }
}
