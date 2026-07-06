using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encryptacion.Interface
{
    public interface IDesencryptacionService
    {
        string DesencryptarValor(string valor,string key);
    }
}
