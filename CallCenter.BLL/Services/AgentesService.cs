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
    public class AgentesService:IAgentesService
    {
        private readonly IUnitOfWork _uw;

        public AgentesService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<AgentesDTOs>> GetAgentes()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "AGENTES");
                var agentes = await _uw.Agentes.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return agentes.Select(agente => new AgentesDTOs
                {
                    IdAgente = agente.IdAgente,
                    NombreAgente = agente.NombreAgente,
                    Puesto = agente.Puesto,
                    Email = agente.Email,
                    Sucursal =agente.Sucursal

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Ocurrio un error al cargar el catalago Categorias:" + ex.Message, null, HttpStatusCode.Found);
            }
        }
    }
}
