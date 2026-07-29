using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface IUsuariosService
    {
        Task<Pagination<List<UsuariosDTOs>>> GetUsuarios(PaginacionUsuariosDTOs valuesDTOs);
        Task<List<RolesUsuarioDTOs>> GetRolUsuarios();
        Task<List<PerfilUsuarioDTOs>> GetUsuariobyId(int IdUsuario);
    }
}
