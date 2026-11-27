using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Helpers.Response;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AlertaController:ControllerBase
    {
        private readonly IAlertasService _alertaService;
        private readonly IConfiguration _config;
        const string _table = "-alertas";

        public AlertaController(IAlertasService alertaService, IConfiguration config)
        {
            _alertaService = alertaService;
            _config = config;
        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<string>>> RevisarTicketsProximosAVencer([FromQuery] int idIncidencia)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<string>
            {
                data = await _alertaService.RevisarTicketsProximosAVencer(idIncidencia),
                message = "Alerta Enviada Exitosamente",
                showMessage = true
            };
        }

    }
}
