using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.BLL.Services;
using CallCenter.Common.Helpers.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly IRolesService _rolService;
        private readonly IConfiguration _config;
        const string _table = "-roles";

        public RolesController(IRolesService rolService, IConfiguration config)
        {
            _rolService = rolService;
            _config = config;
        }

        [HttpPost("get" + _table)]
        public async Task<ActionResult<Pagination<List<UsuariosDTOs>>>> GetUsuarios([FromBody] PaginacionRolesDTOs valuesDTOs)
        {

            var result = await _rolService.GetRoles(valuesDTOs);

            return Ok(result);

        }

       [HttpPost("update" + _table)]
        public async Task<ActionResult<Response<List<CreateIncidenciaDTOs>>>> UpdateRole(
        [FromBody] RolesDTOs datos)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            /*-var incidencia = JsonSerializer.Deserialize<CreateIncidenciaDTOs>(datos);

            CreateIncidenciaDTOs result = new CreateIncidenciaDTOs();

            var rsultado = await _incidenciaService.EditIncidencia(incidencia, archivos, int.Parse(userId));

            */


            return Ok(new CreateIncidenciaDTOs());


        }
    }
}
