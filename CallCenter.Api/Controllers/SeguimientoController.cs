using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Helpers.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class SeguimientoController : ControllerBase
    {
        private readonly ISeguimientoService _seguimientoService;
        private readonly IConfiguration _config;
        const string _table = "-seguimiento";

        public SeguimientoController(ISeguimientoService seguimientoService, IConfiguration config)
        {
            _seguimientoService = seguimientoService;
            _config = config;
        }

        [HttpGet("get"+_table)]
        public async Task<ActionResult<List<SeguimientoDTOs>>> GetSeguimiento([FromQuery] int idIncidencia)
        {

            var result = await _seguimientoService.GetSeguimientos(idIncidencia);

            return Ok(result);


        }
    }
}
