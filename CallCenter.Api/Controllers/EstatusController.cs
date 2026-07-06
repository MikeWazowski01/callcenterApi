using CallCenter.Api.Configuration;
using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using CallCenter.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallCenter.Api.Controllers
{
    [ApiController]  
    [Route("api/v1/[Controller]")]
    [Authorize]
    public class EstatusController:ControllerBase
    {
        private readonly IEstatusService _estatusService;
        private readonly IConfiguration _config;
        const string _table = "-estatus";

        public EstatusController(IEstatusService estatusService, IConfiguration config)
        {
            _estatusService = estatusService;
            _config = config;
        }

        [HttpGet("get-new" + _table)]
        public async Task<ActionResult<Response<List<EstatusDTOs>>>> GetNewEstatus()
        {

            return new Response<List<EstatusDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _estatusService.GetNewEstatus()
            };


        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<List<EstatusDTOs>>>> GetEstatus()
        {

            return new Response<List<EstatusDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _estatusService.GetEstatus()
            };


        }
    }
}
