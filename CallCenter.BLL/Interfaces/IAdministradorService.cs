using CallCenter.BLL.DTOs.Catalogos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface IAdministradorService
    {
        Task<long> RegistrarUsuario(RegistrarUsuarioAdministradorDTOs valuesDTO, int IdUsuario);
        long EditarUsuario(RegistrarUsuarioAdministradorDTOs valuesDTO, int IdUsuario);
        long UpdatePasswordUsuario(UpdatePasswordValidateDTOs values);
    }
}
