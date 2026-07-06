using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class PersonaController:ControllerBase
    {
        private readonly IPersonaService _personaService;
        private readonly IConfiguration _config;
        const string _table = "-persona";

        public PersonaController(IPersonaService personaService, IConfiguration config)
        {
            _personaService = personaService;
            _config = config;
        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<List<PersonaDTOs>>> GetPersona([FromQuery] int IdPersona)
        {

            var result = await _personaService.GetPersona(IdPersona);

            return Ok(result);


        }
    }
}
