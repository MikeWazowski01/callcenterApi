using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.BLL.Services;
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
        [HttpPost("get" + _table)]
        public async Task<ActionResult<Pagination<List<CategoriaListDTOs>>>> GetListPrioridad([FromBody] PaginacionCategoriasDTOs valuesDTOs)
        {

            var result = await _categoriaService.GetListCategoria(valuesDTOs);

            return Ok(result);

        }
        [HttpPost("register" + _table)]
        public ActionResult<Response<long>> RegistrarCategoria(RegistrarEditarCategoraiDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = _categoriaService.RegistrarCategoria(valuesDTO, int.Parse(userId)),
                message = "Categoria Creada Exitosamente",
                showMessage = true
            };
        }

        [HttpPost("editar" + _table)]
        public ActionResult<Response<long>> EditarCategoria(RegistrarEditarCategoraiDTOs valuesDTO)
        {
            var userId = User.FindFirst("IdUsuario")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("No se pudo obtener el IdUsuario del token");

            return new Response<long>
            {
                data = _categoriaService.EditarCategoria(valuesDTO, int.Parse(userId)),
                message = "Categoria Actualizada Exitosamente",
                showMessage = true
            };
        }
    }
}
