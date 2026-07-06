using CallCenter.BLL.DTOs;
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
    public class ResponsableService:IResponsableService
    {
        private readonly IUnitOfWork _uw;

        public ResponsableService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<ResponsableDTOs>> GetResponsables()
        {
            try
            {
                var responsables = await _uw.Responsable.ExecuteStoredProcedureAsync("EXEC uspGetResponsables");

                return responsables.Select(responsable => new ResponsableDTOs
                {
                    IdResponsable = responsable.IdResponsable,
                    NombreResponsable = responsable.NombreResponsable,
                    Puesto = responsable.Puesto,
                    Email = responsable.Email

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de los responsables: " + ex.Message, null, HttpStatusCode.Found);
            }
        }
    }
}
