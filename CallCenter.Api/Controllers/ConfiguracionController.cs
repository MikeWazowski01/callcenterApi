using CallCenter.BLL.DTOs;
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
    public class ConfiguracionController:ControllerBase
    {
        private readonly IConfiguracionService _configuracionService;
        private readonly IConfiguration _config;
        const string _table = "-configuracion";
        public ConfiguracionController(IConfiguracionService configuracionService, IConfiguration config)
        {
            _configuracionService = configuracionService;
            _config = config;
        }



        [HttpPost("get" + _table)]
        public async Task<ActionResult<Pagination<List<ConfiguracionListDTOs>>>> GetListConfiguracion([FromBody] PaginacionCondfiguracionDTOs valuesDTOs)
        {

            var result = await _configuracionService.GetConfiguraciones(valuesDTOs);

            return Ok(result);

        }

        [HttpPost("editar" + _table)]
        public ActionResult<Response<long>> EditarConfiguracion(ConfiguracionDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = _configuracionService.EditarConfiguracion(valuesDTO, int.Parse(userId)),
                message = "La Configuración Se Actulizo Exitosamente",
                showMessage = true
            };
        }
    }
}
