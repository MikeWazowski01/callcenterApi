using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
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
    }
}
