using CallCenter.BLL.DTOs;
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
    public class MenuController:ControllerBase
    {
        private readonly IMenuService _menuService;
        private readonly IConfiguration _config;
        const string _table = "-menu";

        public MenuController(IMenuService menuService, IConfiguration config)
        {
            _menuService = menuService;
            _config = config;
        }

        [HttpGet("get" + _table)]
        public async Task<ActionResult<Response<List<MenuDTOs>>>> GetMenu()
        {

            return new Response<List<MenuDTOs>>
            {
                data = await _menuService.GetMenu()
            };
        }
        [HttpGet("get-rol" + _table)]
        public async Task<ActionResult<Response<List<MenuDTOs>>>> GetMenuRoles()
        {

            return new Response<List<MenuDTOs>>
            {
                data = await _menuService.GetMenuRoles()
            };
        }

    }
}
