using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.BLL.Services;
using CallCenter.Common.Helpers.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class UsuariosController:ControllerBase
    {
        private readonly IUsuariosService _usuarioService;
        private readonly IConfiguration _config;
        const string _table = "-usuarios";

        public UsuariosController(IUsuariosService usuarioService, IConfiguration config)
        {
            _usuarioService = usuarioService;
            _config = config;
        }

        [HttpPost("get" + _table)]
        public async Task<ActionResult<Pagination<List<UsuariosDTOs>>>> GetUsuarios([FromBody] PaginacionUsuariosDTOs valuesDTOs)
        {

            var result = await _usuarioService.GetUsuarios(valuesDTOs);

            return Ok(result);

        }

        [HttpGet("get-roles" + _table)]
        public async Task<ActionResult<Response<List<RolesUsuarioDTOs>>>> GetRolUsuarios()
        {

            return new Response<List<RolesUsuarioDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _usuarioService.GetRolUsuarios()
            };


        }

        [HttpGet("get" + _table + "byId")]
        public async Task<ActionResult<Response<PerfilUsuarioDTOs>>> GetUsuariobyId()
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            var result = await _usuarioService.GetUsuariobyId(int.Parse(userId));

            return Ok(result);


        }

    }
}
