using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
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
    public class SeguimientoService : ISeguimientoService
    {
        private readonly IUnitOfWork _uw;

        public SeguimientoService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<SeguimientoDTOs>> GetSeguimientos(int idIncidencia)
        {
            try
            {
                var param = new[]
                {
                     new SqlParameter("@IdIncidencia", idIncidencia),
                };

                var seguimientos = await _uw.Seguimiento.ExecuteStoredProcedureAsync("EXEC uspGetSeguimientos @IdIncidencia", param);

                var lista = seguimientos.Select(seguimiento =>
                {
        
                    return new SeguimientoDTOs
                    {
                        IdSeguimiento = seguimiento.IdSeguimiento,
                        FechaRegistro = seguimiento.FechaRegistro,
                        Descripcion = seguimiento.Descripcion,
                        Categoria = seguimiento.Categoria,
                        Usuario = seguimiento.Usuario,
                    };
                }).ToList();


                return lista;

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de los Seguimientos: " + ex.Message, null, HttpStatusCode.Found);

            }
        }
    }
}
