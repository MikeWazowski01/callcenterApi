using CallCenter.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Repositories.Interfaces
{
    public interface IMenuService
    {
        Task<List<MenuDTOs>> GetMenu();
        Task<List<MenuDTOs>> GetMenuRoles();
    }
}
