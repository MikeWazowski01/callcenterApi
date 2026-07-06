using CallCenter.BLL.DTOs;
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
    public class CategoriasController:ControllerBase
    {
        private readonly ICategoriaService _categoriaService;
        private readonly IConfiguration _config;
        const string _table = "-categoria";

        public CategoriasController(ICategoriaService categoriaService, IConfiguration config)
        {
            _categoriaService = categoriaService;
            _config = config;
        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<List<CategoriaDTOs>>>> GetEstatus()
        {

            return new Response<List<CategoriaDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _categoriaService.GetCategorias()
            };


        }
    }
}
