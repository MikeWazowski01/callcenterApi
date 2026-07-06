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
    public class ClientesController:ControllerBase
    {
        private readonly IClientesService _clienteService;
        private readonly IConfiguration _config;
        const string _table = "-clientes";

        public ClientesController(IClientesService clienteService, IConfiguration config)
        {
            _clienteService = clienteService;
            _config = config;
        }

        [HttpPost("get" + _table)]
        public async Task<ActionResult<Pagination<List<ClientesResponse>>>> GetClientes([FromBody] PaginacionClientesDTOs valuesDTOs)
        {

            var result = await _clienteService.GetClientes(valuesDTOs);

            return Ok(result);


        }
    }
}
