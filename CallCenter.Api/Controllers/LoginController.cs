using CallCenter.Api.Configuration;
using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using Encryptacion.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class LoginController:ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly IConfiguration _config;
        private readonly IDesencryptacionService _desencryptacionService;

        public LoginController(ILoginService loginService, IDesencryptacionService desencryptacionService, IConfiguration config)
        {
            _loginService = loginService;
            _config = config;
            _desencryptacionService = desencryptacionService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<Response<ResponseLoginDTO>>>Login(RequestLoginDTO valuesDTO)
        {
            try
            {
                var detalleUsuario = await _loginService.Login(valuesDTO);

                if (detalleUsuario.IdUsuario == 0)
                {
                    throw new ExceptionError("Error de inicio de sesión: credenciales incorrectas.", null, HttpStatusCode.Unauthorized);
                }

                if(!detalleUsuario.PassworValidado)
                    return StatusCode(403, new
                    {
                        codigo = "PASSWORD_CHANGE_REQUIRED",
                        mensaje = "Requiere cambio de contraseña por defecto.",
                        usuario = detalleUsuario.Usuario
                    });
               // return StatusCode(StatusCodes.Status403Forbidden, "Requiere cambio de Contraseña");

                List<MenuDTOs> menu = new List<MenuDTOs>();

                menu = await _loginService.GetMenu(detalleUsuario.IdUsuario);

                return new Response<ResponseLoginDTO>
                {
                    message = $"Bienvenido {detalleUsuario.NombreUsuario}",
                    showMessage = true,
                    data = new ResponseLoginDTO
                    {
                        token = JWTConfiguration.GetToken(menu, detalleUsuario, _config,_desencryptacionService),
                        NombreUsuario = detalleUsuario.NombreUsuario,
                        Email = detalleUsuario.Email
                    }
                };
            }catch(Exception ex)
            {
                throw new ExceptionError("Tuvimos un problemas para validar la informacion:" + ex.Message, null, HttpStatusCode.BadRequest);
            }
        }
    }
}
