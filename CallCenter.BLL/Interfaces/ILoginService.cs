using CallCenter.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface ILoginService
    {
        Task<DetalleUsuarioLoginDTO> Login(RequestLoginDTO valuesDTO);
        Task<List<MenuDTOs>> GetMenu(int IdUsuario);
    }
}
