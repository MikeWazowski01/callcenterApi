using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.DAL.Entities;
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
    public class EstatusService : IEstatusService
    {
        private readonly IUnitOfWork _uw;

        public EstatusService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<EstatusDTOs>> GetEstatus()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "ESTATUS");
                var estatus = await _uw.Estatus.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return estatus.Select(estatu => new EstatusDTOs
                {
                    IdEstatus = estatu.IdEstatus,
                    Codigo = estatu.Codigo
                    
                }).ToList();

            }
            catch(Exception ex)
            {
                 throw new ExceptionError("Tuvimos un problema al cargar las opciones de los Estatus." + ex.Message , null, HttpStatusCode.Found);
            }
        }

        public async Task<List<EstatusDTOs>> GetNewEstatus()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "ESTATUSNEW");
                var estatus = await _uw.Estatus.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return estatus.Select(estatu => new EstatusDTOs
                {
                    IdEstatus = estatu.IdEstatus,
                    Codigo = estatu.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de los Estatus." + ex.Message, null, HttpStatusCode.Found);
            }
        }
    }
}
