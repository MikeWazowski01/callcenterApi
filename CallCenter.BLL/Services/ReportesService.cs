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
    public class ReportesService :IReportesService
    {
        private readonly IUnitOfWork _uw;

        public ReportesService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<ReportesPrioridadEstadoDTOs>> GetReportePrioridadEstado(ParametrosReportesEstadoPrioridadDTOs parametros)
        {
            try
            {
                int totalRegistros = 0;

                var param = new[]
                {
        
                     new SqlParameter("@FechaInicio", parametros.FechaInicio),
                     new SqlParameter("@FechaFin", parametros.FechaFin),
                     new SqlParameter("@Prioridad", parametros.Prioridad),
                     new SqlParameter("@Estatus", parametros.Estatus)

                };

                var reportes = await _uw.ReportePrioridadEstatus.ExecuteStoredProcedureAsync("EXEC uspGetReporteIncidenciaEstadoPrioridad @FechaInicio,@FechaFin,@Prioridad,@Estatus", param);

                var data_reporte = reportes.Select(reporte =>
                {
                    

                    return new ReportesPrioridadEstadoDTOs
                    {
                        Folio = reporte.Folio,
                        NoCliente = reporte.NoCliente,
                        Persona = reporte.Persona,
                        EsCliente = reporte.EsCliente,
                        IncidenciaDetalle = reporte.IncidenciaDetalle,
                        AnalisisOrigen = reporte.AnalisisOrigen,
                        SolucionAcuerdo = reporte.SolucionAcuerdo,
                        CompromisoMejora = reporte.CompromisoMejora,
                        FechaRegistro = reporte.FechaRegistro,
                        FechaLimite = reporte.FechaLimite,
                        Da = reporte.Da,
                        DiasTotalesAtencion = reporte.DiasTotalesAtencion,              
                        NombreResponsable = reporte.NombreResponsable,
                        Prioridad = reporte.Prioridad,
                        Categoria = reporte.Categoria,
                        Estatus = reporte.Estatus,
                        FechaFinalizacion = reporte.FechaFinalizacion

                    };
                }).ToList();


                return data_reporte;
            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }
        }
    }
}
