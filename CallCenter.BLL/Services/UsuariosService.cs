using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using CallCenter.ToolsEF.UnitOfWork;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using MimeKit.Text;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class UsuariosService:IUsuariosService
    {
        private readonly IUnitOfWork _uw;

        public UsuariosService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<Pagination<List<UsuariosDTOs>>> GetUsuarios(PaginacionUsuariosDTOs valuesDTOs)
        {
            try
            {
                int totalRegistros = 0;
                var param = new[]
                {
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = valuesDTOs.PageNumber },
                     new SqlParameter("@PageSize", SqlDbType.Int) { Value = valuesDTOs.PageSize },
                     new SqlParameter("@Usuario", SqlDbType.VarChar,30) { Value =valuesDTOs.Usuario},
                     new SqlParameter("@NombreUsuario", SqlDbType.VarChar,150) { Value =valuesDTOs.NombreUsuario},
                     new SqlParameter("@Email", SqlDbType.VarChar,50) { Value =valuesDTOs.Email},
                     new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value =valuesDTOs.FechaRegistro ?? (object)DBNull.Value},
                     new SqlParameter("@Activo", SqlDbType.Bit) { Value =valuesDTOs.Activo ?? (object)DBNull.Value },

                };

                var usuarios = await _uw.Usuarios.ExecuteStoredProcedureAsync("EXEC uspGetUsuarios @PageNumber,@PageSize,@Usuario,@NombreUsuario,@Email,@FechaRegistro,@Activo", param);

                var lista = usuarios.Select(usuario =>
                {
                    totalRegistros = usuario.TotalRegistros;

                    return new UsuariosDTOs
                    {
                        IdUsuario = usuario.IdUsuario,
                        Usuario = usuario.Login,
                        NombreUsuario = usuario.NombreUsuario,
                        Email = usuario.Email,
                        Estatus = usuario.Activo == true ? "ACTIVO" : "ELIMINADO",
                        FechaRegistro = usuario.FechaRegistro,
                        IdRol = usuario.IdRol
                    };
                }).ToList();

                int totalPages = (int)Math.Ceiling((double)totalRegistros / valuesDTOs.PageSize);
                int from = totalRegistros > 0 ? ((valuesDTOs.PageNumber - 1) * valuesDTOs.PageSize) + 1 : 0;

                return new Pagination<List<UsuariosDTOs>>
                {
                    elements = lista,
                    page = valuesDTOs.PageNumber,
                    from = from,
                    totalPage = totalPages,
                    pageSize = valuesDTOs.PageSize,
                    totalRecords = totalRegistros
                };
            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de los usuarios: " + ex.Message, null, HttpStatusCode.Found);

            }

        }
        
        public async Task<List<RolesUsuarioDTOs>> GetRolUsuarios()
        {
            try
            {

                var param = new SqlParameter("@Opcion", "ROLES-USUARIOS");

                var roles_usuarios = await _uw.Roles.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return roles_usuarios.Select(rol_usuario => new RolesUsuarioDTOs
                {
                    IdRol = rol_usuario.IdRol,
                    NombreRol = rol_usuario.NombreRol

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de los Estatus." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<PerfilUsuarioDTOs>> GetUsuariobyId(int IdUsuario)
        {
            try
            {

                var param = new SqlParameter("@IdUsuario", IdUsuario);

                var perfil = await _uw.PerfilUsuario.ExecuteStoredProcedureAsync("EXEC uspGetPerfilUsuario @IdUsuario", param);

                return perfil.Select(perfil_usuario => new PerfilUsuarioDTOs
                {
                    Usuario=perfil_usuario.Usuario,
                    NombreUsuario = perfil_usuario.NombreUsuario,
                    Email=perfil_usuario.Email,
                    Avatar = perfil_usuario.Avatar
                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al actualizar el perfil del usuario." + ex.Message, null, HttpStatusCode.Found);
            }
        }

    }
}
