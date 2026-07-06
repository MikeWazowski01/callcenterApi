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
    public interface IRolesService
    {
        Task<Pagination<List<RolesDTOs>>> GetRoles(PaginacionRolesDTOs valuesDTOs);
    }
}
