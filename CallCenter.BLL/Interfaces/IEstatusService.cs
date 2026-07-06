using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface IEstatusService
    {
        Task<List<EstatusDTOs>> GetEstatus();
        Task<List<EstatusDTOs>> GetNewEstatus();
    }
}
