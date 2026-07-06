using CallCenter.BLL.DTOs;
using CallCenter.Common.Exceptions;
using CallCenter.DAL.Context;
using CallCenter.DAL.Entities;
using CallCenter.DAL.Repositories.Interfaces;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Linq.Expressions;
using System.Net;

namespace CallCenter.DAL.Repositories.Implementations
{
    public class MenuService : IMenuService
    {
        private readonly IUnitOfWork _uw;

        public MenuService(IUnitOfWork uw) { _uw = uw;}

        public async Task<List<MenuDTOs>> GetMenu()
        {
            Expression<Func<Menu, bool>> filter = x => true && x.Activo == true;
            Expression<Func<Menu, object>> orderBy = x => x.Orden;

            var menus = await _uw.Menu.GetListAsync(predicate: filter, orderBy: q => q.OrderBy(orderBy));

            return menus.Select(menu => new MenuDTOs
            {
                IdMenu = menu.IdMenu,
                NombreMenu = menu.NombreMenu,
                Ruta = menu.Ruta,
                Icon = menu.Icon,
                Orden = menu.Orden,
                IdMenuPadre = menu.IdMenuPadre,
                //Checked = false,
                SubMenus = (menus.Select(menu => new MenuDTOs {
                    IdMenu = menu.IdMenu,
                    NombreMenu = menu.NombreMenu,
                    Ruta = menu.Ruta,
                    Icon = menu.Icon,
                    Orden = menu.Orden,
                    IdMenuPadre = menu.IdMenuPadre,
                   // Checked = false,
                }).Where(x => x.IdMenuPadre == menu.IdMenu).OrderBy(o=>o.Orden).ToList())
            }).Where(x => x.IdMenuPadre is null).ToList();
        }

        public async Task<List<MenuDTOs>> GetMenuRoles()
        {
            try
            {

                var menus = await _uw.MenusUsuario.ExecuteStoredProcedureAsync("EXEC uspGetMenusRoles");

                var data = menus;
                return menus.Select(menu => new MenuDTOs
                {
                    IdMenu = menu.IdMenu,
                    NombreMenu = menu.NombreMenu,
                    Ruta = menu.Ruta,
                    Icon = menu.Icon,
                    Orden = menu.Orden,
                    IdMenuPadre = menu.IdMenuPadre,
                    Permisos = menu.Permisos,
                    MenuPermisos = permisos(menu.Permisos),
                    SubMenus = (menus.Select(menu => new MenuDTOs
                    {
                        IdMenu = menu.IdMenu,
                        NombreMenu = menu.NombreMenu,
                        Ruta = menu.Ruta,
                        Icon = menu.Icon,
                        Orden = menu.Orden,
                        IdMenuPadre = menu.IdMenuPadre,
                        Permisos = menu.Permisos,
                        MenuPermisos = permisos(menu.Permisos),
                    }).Where(x => x.IdMenuPadre == menu.IdMenu).OrderBy(o => o.Orden).ToList())
                }).Where(x => x.IdMenuPadre is null).ToList();
            }
            catch (Exception ex)
            {
                throw new ExceptionError("No se pudieron cargar las opciones del menú. Por favor, intenta de nuevo." + ex.Message, null, HttpStatusCode.Found);

            }

        }


        public List<PermisosDTOs> permisos(string permisos)
        {

            if (string.IsNullOrWhiteSpace(permisos))
                return new List<PermisosDTOs>();

            return permisos
                .Split(',')
                .Select(p => new PermisosDTOs { Permiso = p.Trim() })
                .ToList();
        }
    }
}
