using CallCenter.BLL.DTOs;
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
    public class ConfiguracionService:IConfiguracionService
    {
        private readonly IUnitOfWork _uw;

        public ConfiguracionService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<Pagination<List<ConfiguracionListDTOs>>> GetConfiguraciones(PaginacionCondfiguracionDTOs valuesDTOs)
        {
            try
            {
                int totalRegistros = 0;
                var param = new[]
                {
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = valuesDTOs.PageNumber },
                     new SqlParameter("@PageSize", SqlDbType.Int) { Value = valuesDTOs.PageSize },
                     new SqlParameter("@Valor", SqlDbType.VarChar,30) { Value =valuesDTOs.Valor},
                     new SqlParameter("@Activo", SqlDbType.Bit) { Value =valuesDTOs.Activo ?? (object)DBNull.Value },
                };

                var configuraciones_generales = await _uw.ConfiguracionesGenerales.ExecuteStoredProcedureAsync("EXEC uspGetConfiguraciones @PageNumber,@PageSize,@Valor,@Activo", param);

                var lista = configuraciones_generales.Select(configuracion =>
                {
                    totalRegistros = configuracion.TotalRegistros;

                    return new ConfiguracionListDTOs
                    {
                        IdConfiguracion = configuracion.IdConfiguracion,
                        Valor = configuracion.Valor,
                        Activo = configuracion.Activo == true ? "ACTIVO" : "INACTIVO"
                    };
                }).ToList();

                int totalPages = (int)Math.Ceiling((double)totalRegistros / valuesDTOs.PageSize);
                int from = totalRegistros > 0 ? ((valuesDTOs.PageNumber - 1) * valuesDTOs.PageSize) + 1 : 0;

                return new Pagination<List<ConfiguracionListDTOs>>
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
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las configuraciones: " + ex.Message, null, HttpStatusCode.Found);

            }

        }

        public long EditarConfiguracion(ConfiguracionDTOs valuesDTO, int IdUsuario)
        {
            var configuracion_existe = _uw.ConfiguracionesGenerales.GetData(d => d.IdConfiguracion == valuesDTO.IdConfiguracion);

            if (configuracion_existe is null)
            {
                throw new ExceptionError($"La configuracion no esta registrada", null, HttpStatusCode.Conflict);

            }


            configuracion_existe.Valor = valuesDTO.Valor;
            configuracion_existe.UsuarioEdito = IdUsuario;
            configuracion_existe.FechaEdicion = DateTime.Now;

            _uw.ConfiguracionesGenerales.Update(configuracion_existe);
            _uw.Save();


            return configuracion_existe.IdConfiguracion;

        }
    }
}
