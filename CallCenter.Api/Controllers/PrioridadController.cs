using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.BLL.Services;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class PrioridadController:ControllerBase
    {
        private readonly IPrioridadService _prioridadService;
        private readonly IConfiguration _config;
        const string _table = "-prioridad";

        public PrioridadController(IPrioridadService prioridadService, IConfiguration config)
        {
            _prioridadService = prioridadService;
            _config = config;
        }


        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<List<PrioridadDTOs>>>> GetPrioridad()
        {
            
            return new Response<List<PrioridadDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _prioridadService.GetPrioridad()
            };


        }

        [HttpPost("get" + _table)]
        public async Task<ActionResult<Pagination<List<PrioridadListDTOs>>>> GetListPrioridad([FromBody] PaginacionPrioridadesDTOs valuesDTOs)
        {

            var result = await _prioridadService.GetListPrioridad(valuesDTOs);

            return Ok(result);

        }
        [HttpPost("register" + _table)]
        public ActionResult<Response<long>> RegistrarPrioridad(RegistrareEditarPrioridadDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = _prioridadService.RegistrarPrioridad(valuesDTO, int.Parse(userId)),
                message = "La prioridad fue Creada Exitosamente",
                showMessage = true
            };
        }

        [HttpPost("editar" + _table)]
        public ActionResult<Response<long>> EditarPrioridad(RegistrareEditarPrioridadDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = _prioridadService.EditarPrioridad(valuesDTO, int.Parse(userId)),
                message = "La Prioridad Se Actulizo Exitosamente",
                showMessage = true
            };
        }

    }
}
