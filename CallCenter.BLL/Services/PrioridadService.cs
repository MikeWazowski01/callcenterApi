using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
using CallCenter.Common.Methods;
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
    public class PrioridadService : IPrioridadService
    {
        private readonly IUnitOfWork _uw;

        public PrioridadService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<PrioridadDTOs>> GetPrioridad()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "PRIORIDADES");
                var prioridad = await _uw.Prioridad.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return prioridad.Select(prioridad => new PrioridadDTOs
                {
                    IdPrioridad = prioridad.IdPrioridad,
                    Codigo = prioridad.Codigo
                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de las prioridades: " + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<Pagination<List<PrioridadListDTOs>>> GetListPrioridad(PaginacionPrioridadesDTOs valuesDTOs)
        {
            try
            {
                int totalRegistros = 0;
                var param = new[]
                {
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = valuesDTOs.PageNumber },
                     new SqlParameter("@PageSize", SqlDbType.Int) { Value = valuesDTOs.PageSize },
                     new SqlParameter("@Prioridad", SqlDbType.VarChar,30) { Value =valuesDTOs.Prioridad},
                     new SqlParameter("@Color", SqlDbType.VarChar,150) { Value =valuesDTOs.Color},
                     new SqlParameter("@Activo", SqlDbType.Bit) { Value =valuesDTOs.Activo ?? (object)DBNull.Value },

                };

                var prioridades = await _uw.Prioridad.ExecuteStoredProcedureAsync("EXEC uspGetPrioridades @PageNumber,@PageSize,@Prioridad,@Color,@Activo", param);

                var lista = prioridades.Select(prioridad =>
                {
                    totalRegistros = prioridad.TotalRegistros;

                    return new PrioridadListDTOs
                    {
                        IdPrioridad = prioridad.IdPrioridad,
                        Codigo = prioridad.Codigo,
                        Color = prioridad.Color,
                        Activo = prioridad.Activo == true ? "ACTIVO" : "INACTIVO"
                    };
                }).ToList();

                int totalPages = (int)Math.Ceiling((double)totalRegistros / valuesDTOs.PageSize);
                int from = totalRegistros > 0 ? ((valuesDTOs.PageNumber - 1) * valuesDTOs.PageSize) + 1 : 0;

                return new Pagination<List<PrioridadListDTOs>>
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
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las prioridades: " + ex.Message, null, HttpStatusCode.Found);

            }

        }

        public long RegistrarPrioridad(RegistrareEditarPrioridadDTOs valuesDTO, int IdUsuario)
        {
            var prioridad_existe = _uw.Prioridad.GetData(d => d.Codigo == valuesDTO.Prioridad);

            if (prioridad_existe is not null)
            {
                throw new ExceptionError($"Ya Existe un registro con este nombre", null, HttpStatusCode.Conflict);
            }

 
            var insert = new Prioridad
            {
                Codigo = valuesDTO.Prioridad.ToUpper(),
                Color = valuesDTO.Color,
                Activo = true,
                UsuarioRegistro = IdUsuario,
                FechaRegistro = DateTime.Now,
                UsuarioEdicion = IdUsuario,
                FechaEdicion = DateTime.Now
            };
            _uw.Prioridad.Add(insert);
            _uw.Save();
            if (insert.IdPrioridad == 0) throw new Exception(message: "tuvimos un problema al crear la prioridad. Inténtalo de nuevo.");
       
            return insert.IdPrioridad;
        }
        public long EditarPrioridad(RegistrareEditarPrioridadDTOs valuesDTO, int IdUsuario)
        {
            var prioridad_existe = _uw.Prioridad.GetData(d =>  d.IdPrioridad == valuesDTO.IdPrioridad);

            if (prioridad_existe is null)
            {
                throw new ExceptionError($"La prioridad no esta registrada", null, HttpStatusCode.Conflict);

            }

            var prioridad = _uw.Prioridad.GetData(d => d.Codigo == valuesDTO.Prioridad && d.IdPrioridad != valuesDTO.IdPrioridad);

            if (prioridad is not null)
            {
                throw new ExceptionError($"Ya Existe un registro con este nombre", null, HttpStatusCode.Conflict);
            }

            prioridad_existe.Codigo = valuesDTO.Prioridad.ToUpper();
            prioridad_existe.Color = valuesDTO.Color;
            prioridad_existe.Activo = valuesDTO.Activo;
            prioridad_existe.UsuarioEdicion = IdUsuario;
            prioridad_existe.FechaEdicion = DateTime.Now;

            _uw.Prioridad.Update(prioridad_existe);
            _uw.Save();


            return prioridad_existe.IdPrioridad;

        }

    }
}
