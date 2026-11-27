using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Context;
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
    public class AlertaService:IAlertasService
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _uw;

        public AlertaService(AppDbContext context, IEmailService emailService, IUnitOfWork uw)
        {
            _uw = uw;
            _context = context;
            _emailService = emailService;
        }

        public async Task<string> RevisarTicketsProximosAVencer(int idIncidencia)
        {
            var ahora = DateTime.UtcNow;
            var umbral = ahora.AddHours(1);

            try
            {

                var parametros = new List<SqlParameter>
                  {
                     new SqlParameter("@IdIncidencia", idIncidencia)

                };

                List<IncidenciaAlertaDTOs> alertas = new List<IncidenciaAlertaDTOs>();

                await using (var data = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspGetIncidenciasAlertas", parametros))
                {
                   

                    while (await data.ReadAsync())
                    {
                        IncidenciaAlertaDTOs alerta = new IncidenciaAlertaDTOs();

                        alerta.Folio = data.GetString(data.GetOrdinal("Folio"));
                        alerta.IncidenciaDetalle = data.GetString(data.GetOrdinal("IncidenciaDetalle"));
                        alerta.FechaInicio = data.GetString(data.GetOrdinal("FechaInicio"));
                        alerta.FechaFin = data.GetString(data.GetOrdinal("FechaFin"));
                        alerta.EmailResponsable = data.GetString(data.GetOrdinal("EmailResponsable"));
                        alerta.NombreResponsable = data.GetString(data.GetOrdinal("NombreResponsable"));
                        alerta.EmailAgentes = data.GetString(data.GetOrdinal("EmailAgentes"));
                        alerta.IdMessageEmail = data.GetString(data.GetOrdinal("IdMessageEmail"));
                        alerta.Mensaje = data.GetString(data.GetOrdinal("Mensaje"));

                        alertas.Add(alerta);
      

                    }
                }
                   
                /*
                 var lista = incidencia_alertas.Select(incidencia_alertas =>
                    {
                        return new IncidenciaAlertaDTOs
                        {
          
                            Folio = incidencia_alertas.Folio,
                            IncidenciaDetalle = incidencia_alertas.IncidenciaDetalle,
                            FechaInicio = incidencia_alertas.FechaInicio,
                            FechaFin = incidencia_alertas.FechaFin,
                            EmailResponsable = incidencia_alertas.EmailResponsable,
                            NombreResponsable = incidencia_alertas.NombreResponsable,
                            EmailAgentes = incidencia_alertas.EmailAgentes,
                            IdMessageEmail = incidencia_alertas.IdMessageEmail,
                            Mensaje = incidencia_alertas.Mensaje
                    };
                }).ToList();*/

                foreach (var ticket in alertas)
                {
                    await _emailService.EnviarAlertaVencimiento(ticket);
                  
                }

                return "Alerta Enviada Exitosamente..!!";

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }

            
        }
    }
}
