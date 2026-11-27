using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Methods;
using CallCenter.DAL.Entities;
using CallCenter.DAL.Repositories;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using Microsoft.AspNetCore.Http;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class LoginService:ILoginService
    {
        private readonly IUnitOfWork _uw;

        public LoginService(IUnitOfWork uw) { 
            _uw = uw;
        }

        public async Task<DetalleUsuarioLoginDTO> Login(RequestLoginDTO valuesDTO)
        {
            try
            {
                bool bitUserExist = false;
                DetalleUsuarioLoginDTO detailUserLoginDto = new DetalleUsuarioLoginDTO();
                Expression<Func<Usuario, bool>> filter = a => a.Login == valuesDTO.usuario.ToLower();
                var usuario = _uw.Usuario.GetData(predicate: filter);


                if (usuario is null)
                    throw new ExceptionError("El usuario o la contraseña no coinciden. Inténtalo de nuevo.", null, HttpStatusCode.Unauthorized);

                if (usuario is not null)
                {
                    if (GeneratePassword.VerifyPasswordHash(valuesDTO.password, usuario.Password, usuario.recoveryCode))
                    {
                        if (usuario.Activo)
                        {

                            detailUserLoginDto = new DetalleUsuarioLoginDTO
                            {
                                IdUsuario = usuario.IdUsuario,
                                Usuario = usuario.Login,
                                NombreUsuario = usuario.NombreUsuario,
                                Email = usuario.Email,
                                PassworValidado =usuario.PaswordValidado
                            };
                            bitUserExist = true;

                        }
                        else
                        {
                            throw new ExceptionError("El usuario esta Inactivo, Es necesario contactar al administrador..", null, HttpStatusCode.Unauthorized);
                        }

                    }
                    else
                    {
                        bitUserExist = false;
                    }


                }

                return detailUserLoginDto;
            }
            catch (Exception ex)
            {
                throw new ExceptionError("Le servicio de login ha fallado: ." + ex.Message, null, HttpStatusCode.BadRequest);

            }

        }

        public async Task<List<MenuDTOs>> GetMenu(int IdUsuario)
        {
            try
            {
                var param = new SqlParameter("@IdUsuario", SqlDbType.Int)
                {
                    Value= IdUsuario
                };
                var menus = await _uw.MenusUsuario.ExecuteStoredProcedureAsync("EXEC uspGetMenusUsuario @IdUsuario", param);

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
                    SubMenus = (menus.Select(menu => new MenuDTOs
                    {
                        IdMenu = menu.IdMenu,
                        NombreMenu = menu.NombreMenu,
                        Ruta = menu.Ruta,
                        Icon = menu.Icon,
                        Orden = menu.Orden,
                        IdMenuPadre = menu.IdMenuPadre,
                    }).Where(x => x.IdMenuPadre == menu.IdMenu).OrderBy(o => o.Orden).ToList())
                }).Where(x => x.IdMenuPadre is null).ToList();
            }
            catch(Exception ex)
            {
                throw new ExceptionError("No se pudieron cargar las opciones del menú. Por favor, intenta de nuevo." + ex.Message, null, HttpStatusCode.Found);

            }

        }
    }
}
