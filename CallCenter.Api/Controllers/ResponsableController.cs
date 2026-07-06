using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Helpers.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class ResponsableController:ControllerBase
    {
        private readonly IResponsableService _responsableService;
        private readonly IConfiguration _config;
        const string _table = "-responsables";

        public ResponsableController(IResponsableService responsableService, IConfiguration config)
        {
            _responsableService = responsableService;
            _config = config;
        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<List<ResponsableDTOs>>>> GetResponsables()
        {

            return new Response<List<ResponsableDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _responsableService.GetResponsables()
            };


        }
    }
}
