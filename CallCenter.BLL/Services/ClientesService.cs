using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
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
    public class ClientesService:IClientesService
    {
        private readonly IUnitOfWork _uw;

        public ClientesService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<Pagination<List<ClientesDTOs>>> GetClientes(PaginacionClientesDTOs valuesDTOs)
        {
            try
            {
                int totalRegistros = 0;

                var param = new[]
              {
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = valuesDTOs.PageNumber },
                     new SqlParameter("@PageSize", SqlDbType.Int) { Value = valuesDTOs.PageSize },
                     new SqlParameter("@GFCLINO1", SqlDbType.VarChar,100) { Value =valuesDTOs.GFCLINO1.Trim().ToUpper()},
                     new SqlParameter("@GFCLIAP1", SqlDbType.VarChar,100) { Value =valuesDTOs.GFCLIAP1.Trim().ToUpper()},
                     new SqlParameter("@GFCLIAP2", SqlDbType.VarChar,100) { Value =valuesDTOs.GFCLIAP2.Trim().ToUpper()},
                     new SqlParameter("@GFCLICUR", SqlDbType.VarChar,25) { Value =valuesDTOs.GFCLICUR.Trim().ToUpper()},
                     new SqlParameter("@GFCLICAG", SqlDbType.VarChar,300) { Value =valuesDTOs.GFCLICAG.Trim().ToUpper()},

                };

                var clientes = await _uw.Clientes.ExecuteStoredProcedureAsync("EXEC uspGetBuscarClientes @PageNumber,@PageSize,@GFCLINO1,@GFCLIAP1,@GFCLIAP2,@GFCLICUR,@GFCLICAG", param);

                var lista = clientes.Select(cliente =>
                {
                    totalRegistros = cliente.TotalRegistros;

                    return new ClientesDTOs
                    {
                        GFCLINUM = cliente.GFCLINUM,
                        GFCLINOM = cliente.GFCLINOM,
                        GFCLINO1 = cliente.GFCLINO1,
                        GFCLINO2 = cliente.GFCLINO2,
                        GFCLIAP1 = cliente.GFCLIAP1,
                        GFCLIAP2 = cliente.GFCLIAP2,
                        GFCLITEL = cliente.GFCLITEL,
                        GFCLIDIR = cliente.GFCLIDIR,
                        GRUPO = cliente.GRUPO,
                        GFCLICUR = cliente.GFCLICUR,
                        GFCLIFNA = cliente.GFCLIFNA,
                        GFCLIINE = cliente.GFCLIINE,
                        TAPAINOM = cliente.TAPAINOM,
                        TAPAICOD = cliente.TAPAICOD,
                        TADEPNOM = cliente.TADEPNOM,
                        TADEPCOD = cliente.TADEPCOD,
                        TAMUNNOM = cliente.TAMUNNOM,
                        TAMUNCOD = cliente.TAMUNCOD,
                        TABARNOM = cliente.TABARNOM,
                        TABARCOD = cliente.TABARCOD,
                        SUCURSALGRUP = cliente.SUCURSALGRUP,
                        INCIDENCIA = cliente.INCIDENCIA,
                        CICLO = cliente.CICLO,
                        OFICIAL = cliente.OFICIAL


                    };
                }).ToList();

                int totalPages = (int)Math.Ceiling((double)totalRegistros / valuesDTOs.PageSize);
                int from = totalRegistros > 0 ? ((valuesDTOs.PageNumber - 1) * valuesDTOs.PageSize) + 1 : 0;

                return new Pagination<List<ClientesDTOs>>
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
                throw new ExceptionError("Tuvimos un problema al cargar los datos de los clientes: " + ex.Message, null, HttpStatusCode.Found);

            }

        }

    }
}
