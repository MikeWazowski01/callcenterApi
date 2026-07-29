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
                        Incidencia = reporte.Incidencia,
                        Anio = reporte.Anio,
                        Mes = reporte.Mes,
                        //EsCliente = reporte.Es,
                        Dia = reporte.Dia,
                        FechaCorte = reporte.FechaCorte,
                        Folio = reporte.Folio,
                        Nombre = reporte.Nombre,
                        NoCliente = reporte.NoCliente,
                        FechaRegistro = reporte.FechaRegistro,
                        FechaLimite = reporte.FechaLimite,
                        FechaFinalizacion = reporte.FechaFinalizacion,
                        Estatus = reporte.Estatus,
                        Grupo = reporte.Grupo,
                        Ciclo = reporte.Ciclo,
                        Promotor = reporte.Promotor,
                        ZonaFinanciera = reporte.ZonaFinanciera,
                        Sucursal = reporte.Sucursal,
                        TipoProducto = reporte.TipoProducto,
                        TipoIncidencia = reporte.TipoIncidencia,
                        MotivoIncidencia = reporte.MotivoIncidencia,
                        NombreResponsable = reporte.NombreResponsable,
                        Da = reporte.Da,
                        DiasTotalesAtencion = reporte.DiasTotalesAtencion,
                        NoReenvio = reporte.NoReenvio,
                        Satisfaccion = reporte.Satisfaccion,
                        MotivoAtraso = reporte.MotivoAtraso,
                        AnalisisOrigen = reporte.AnalisisOrigen,
                        SolucionAcuerdo = reporte.SolucionAcuerdo,
                        CompromisoMejora = reporte.CompromisoMejora,
                        MotivoLlamada = reporte.MotivoLlamada,
                        CasoCategorias = reporte.CasoCategorias,
                        //TipoHomologacion = reporte.TipoHomologacion,
                        Homologacion = reporte.Homologacion,
                        AuditoriaRiesgos = reporte.AuditoriaRiesgos,
                        RecibeSeguimiento = reporte.RecibeSeguimiento,
                        MedioContacto = reporte.MedioContacto,
                        Promociones = reporte.Promociones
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
