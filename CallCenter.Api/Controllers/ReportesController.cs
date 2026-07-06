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
    public class ReportesController:ControllerBase
    {
        private readonly IReportesService _reportesService;
        private readonly IConfiguration _config;
   

        public ReportesController(IReportesService reportesService, IConfiguration config)
        {
            _reportesService = reportesService;
            _config = config;
        }

        [HttpPost("get-reporteEstatusPrioridad")]
        public async Task<ActionResult<List<ReportesPrioridadEstadoDTOs>>> GetIncidencias([FromBody] ParametrosReportesEstadoPrioridadDTOs parametros)
        {

            var result = await _reportesService.GetReportePrioridadEstado(parametros);

            return Ok(result);


        }
    }
}
