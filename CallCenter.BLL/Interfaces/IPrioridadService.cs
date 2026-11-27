using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.Common.Helpers.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface IPrioridadService
    {
        Task<List<PrioridadDTOs>> GetPrioridad();
        Task<Pagination<List<PrioridadListDTOs>>> GetListPrioridad(PaginacionPrioridadesDTOs valuesDTOs);
        long EditarPrioridad(RegistrareEditarPrioridadDTOs valuesDTO, int IdUsuario);
        long RegistrarPrioridad(RegistrareEditarPrioridadDTOs valuesDTO, int IdUsuario);

    }
}
