using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.BLL.Services;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class IncidenciaController:ControllerBase
    {
        private readonly IIncidenciaService _incidenciaService;
        private readonly IConfiguration _config;
        const string _table = "-incidencia";

        public IncidenciaController(IIncidenciaService incidenciaService, IConfiguration config)
        {
            _incidenciaService = incidenciaService;
            _config = config;
        }

        [HttpPost("get" + _table)]
        public async Task<ActionResult<Pagination<List<IncidenciaResponse>>>> GetIncidencias([FromBody] PaginacionIncidenciasDTOs valuesDTOs)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            var result = await _incidenciaService.GetIncidencias(valuesDTOs, int.Parse(userId));

            return Ok(result);


        }

        [HttpGet("get" + _table + "byId")]
        public async Task<ActionResult<Response<CreateIncidenciaDTOs>>> GetIncidenciasbyId([FromQuery] int IdIncidencia)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            var result = await _incidenciaService.GetIncidenciasbyId(IdIncidencia, int.Parse(userId));

            return Ok(result);


        }

        [HttpPost("get-grafica" + _table)]
        public async Task<ActionResult<Response<List<GraficaIncidenciaDTOs>>>> GetGraficaIncidencia([FromBody] FiltrosDashboardDTOs valuesDTOs)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            var result = await _incidenciaService.GetGraficaIncidencia(valuesDTOs,int.Parse(userId));

            return Ok(result);


        }

        [HttpPost("get" + _table + "-resumen-operativo")]
        public async Task<ActionResult<Response<CreateIncidenciaDTOs>>> GetResumenOperativo([FromBody] FiltrosDashboardDTOs valuesDTOs)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            var result = await _incidenciaService.GetResumenOperativo(valuesDTOs,int.Parse(userId));

            return Ok(result);


        }


        [HttpPost("get" + _table + "-reenviarEmail")]
        public async Task<ActionResult<Response<bool>>> ReenviarEmail([FromBody] ReenviarEmailDTOs valuesDTOs)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            var result = await _incidenciaService.ReenviarEmail(valuesDTOs, int.Parse(userId));

            return Ok(result);


        }

        [HttpPost("create" + _table)]
        public async Task<ActionResult<Response<List<CreateIncidenciaDTOs>>>> CreateIncidencia(
        [FromForm] string datos,
        [FromForm] List<IFormFile> archivos)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token"); 

            var incidencia = JsonSerializer.Deserialize<CreateIncidenciaDTOs>(datos);

            CreateIncidenciaDTOs result = new CreateIncidenciaDTOs();

            var rsultado = await _incidenciaService.AddIncidencia(incidencia,archivos, int.Parse(userId));

           


            return Ok(new CreateIncidenciaDTOs());


        }
        [HttpPost("update" + _table)]
        public async Task<ActionResult<Response<List<CreateIncidenciaDTOs>>>> UpdateIncidencia(
        [FromForm] string datos,
        [FromForm] List<IFormFile> archivos)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            var incidencia = JsonSerializer.Deserialize<CreateIncidenciaDTOs>(datos);

            CreateIncidenciaDTOs result = new CreateIncidenciaDTOs();

            var rsultado = await _incidenciaService.EditIncidencia(incidencia, archivos, int.Parse(userId));




            return Ok(new CreateIncidenciaDTOs());


        }

        [HttpPut("delete" + _table)]
        public async Task<ActionResult<Response<int>>> DeleteIncidencia([FromQuery] int idIncidencia)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            int resultado = await _incidenciaService.DeleteIncidencia(idIncidencia, int.Parse(userId));

            if (resultado == 0)
                return BadRequest("Erro al Eliminar la incidencia Contacte al Administrador del sistema");
            else
            {
                return new Response<int>
                {
                    message = "OK",
                    showMessage = true,
                    data = resultado
                };
            }

        }

    }
}
