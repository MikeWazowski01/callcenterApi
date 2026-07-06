using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class RolesService:IRolesService
    {
        private readonly IUnitOfWork _uw;

        public RolesService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<Pagination<List<RolesDTOs>>> GetRoles(PaginacionRolesDTOs valuesDTOs)
        {
            try
            {
                int totalRegistros = 0;
                var param = new[]
                {
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = valuesDTOs.PageNumber },
                     new SqlParameter("@PageSize", SqlDbType.Int) { Value = valuesDTOs.PageSize },
                     new SqlParameter("@Rol", SqlDbType.VarChar,150) { Value =valuesDTOs.NombreRol},
                     new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value =valuesDTOs.FechaRegistro ?? (object)DBNull.Value},
                     new SqlParameter("@Estatus", SqlDbType.Bit) { Value =valuesDTOs.Estatus ?? (object)DBNull.Value },

                };

                var roles = await _uw.Roles.ExecuteStoredProcedureAsync("EXEC uspGetRoles @PageNumber,@PageSize,@Rol,@FechaRegistro,@Estatus", param);

                var lista = roles.Select(rol =>
                {
                    totalRegistros = rol.TotalRegistros;

                    return new RolesDTOs
                    {
                        IdRol = rol.IdRol,
                        NombreRol = rol.NombreRol,                        
                        FechaRegistro = rol.FechaRegistro,
                        EstatusNombre = rol.EstatusNombre,
                        Estatus = rol.Estatus
                    };
                }).ToList();

                int totalPages = (int)Math.Ceiling((double)totalRegistros / valuesDTOs.PageSize);
                int from = totalRegistros > 0 ? ((valuesDTOs.PageNumber - 1) * valuesDTOs.PageSize) + 1 : 0;

                return new Pagination<List<RolesDTOs>>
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
    }
}
