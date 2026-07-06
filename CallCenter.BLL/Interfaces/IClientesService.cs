using CallCenter.BLL.DTOs;
using CallCenter.Common.Helpers.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface IClientesService
    {
        Task<Pagination<List<ClientesDTOs>>> GetClientes(PaginacionClientesDTOs valuesDTOs);
    }
}
