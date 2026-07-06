using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Helpers.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class AgentesController:ControllerBase
    {
        private readonly IAgentesService _agenteService;
        private readonly IConfiguration _config;
        const string _table = "-agentes";

        public AgentesController(IAgentesService agenteService, IConfiguration config)
        {
            _agenteService = agenteService;
            _config = config;
        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<List<AgentesDTOs>>>> GetEstatus()
        {

            return new Response<List<AgentesDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _agenteService.GetAgentes()
            };


        }
    }
}
