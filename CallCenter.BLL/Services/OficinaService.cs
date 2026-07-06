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
    public class OficinaService:IOficinasService
    {
        private readonly IUnitOfWork _uw;

        public OficinaService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<OficinasDTOs>> GetOficinas()
        {
            try
            {
                var oficinas = await _uw.Oficinas.ExecuteStoredProcedureAsync("EXEC uspGetOficinas");

                return oficinas.Select(oficina => new OficinasDTOs
                {
                    PAAGECOD = oficina.PAAGECOD,
                    PAAGENOM = oficina.PAAGENOM,
                    PAAGECMA = oficina.PAAGECMA
                    

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las oficinas." + ex.Message, null, HttpStatusCode.Found);
            }
        }
    }
}
