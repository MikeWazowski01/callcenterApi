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
    public class OficinasController:ControllerBase
    {
        private readonly IOficinasService _oficinaService;
        private readonly IConfiguration _config;
        const string _table = "-oficinas";

        public OficinasController(IOficinasService oficinaService, IConfiguration config)
        {
            _oficinaService = oficinaService;
            _config = config;
        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<List<OficinasDTOs>>>> GetOficinas()
        {

            return new Response<List<OficinasDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _oficinaService.GetOficinas()
            };


        }
    }
}
