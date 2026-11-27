using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    //[Authorize]
    public class AdministradorController:ControllerBase
    {
        private readonly IAdministradorService _adminService;
        private readonly IConfiguration _config;
        const string _table = "-usuario";

        public AdministradorController(IAdministradorService adminService, IConfiguration config)
        {
            _adminService = adminService;
            _config = config;
        }

        [HttpPost("register" + _table)]
        public async Task<ActionResult<Response<long>>> RegistrarUsuarios(RegistrarUsuarioAdministradorDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = await _adminService.RegistrarUsuario(valuesDTO, int.Parse(userId)),
                message = "Usuario Creado Exitosamente",
                showMessage = true
            };
        }

        [HttpPost("editar" + _table)]
        public ActionResult<Response<long>> EditarUsuarios(RegistrarUsuarioAdministradorDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = _adminService.EditarUsuario(valuesDTO, int.Parse(userId)),
                message = "Usuario Creado Exitosamente",
                showMessage = true
            };
        }

        /*
        [HttpGet("get-dias")]
        public ActionResult<Response<Configuracion>> EditarUsuarios(RegistrarUsuarioAdministradorDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = _adminService.EditarUsuario(valuesDTO, int.Parse(userId)),
                message = "Usuario Creado Exitosamente",
                showMessage = true
            };
        }*/

        [HttpPost("updatepassword" + _table)]
        public ActionResult<Response<long>> UpdatePasswordUsuario(UpdatePasswordValidateDTOs valuesDTO)
        {
            if(valuesDTO.passwordNuevo != valuesDTO.passwordValidar)
                return StatusCode(400, new
                {
                    codigo = "PASSWORD_INCORRECT",
                    mensaje = "La contraseña Nueva no coincide."
                });

            if (valuesDTO.passwordNuevo == valuesDTO.passwordAnterior)
                return StatusCode(400, new
                {
                    codigo = "PASSWORD_EQUAL",
                    mensaje = "La contraseña debe ser diferente a la Actual."
                });
            if (valuesDTO.passwordNuevo.Contains(valuesDTO.usuario))
                return StatusCode(400, new
            {
                codigo = "PASSWORD_USER",
                mensaje = "La contraseña no debe contener el usuario."
            });
          

            return new Response<long>
            {
                data = _adminService.UpdatePasswordUsuario(valuesDTO),
                message = "Usuario Creado Exitosamente",
                showMessage = true
            };
        }

    }
}
