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
    }
}
