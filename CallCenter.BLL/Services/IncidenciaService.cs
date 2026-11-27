using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Context;
using CallCenter.DAL.Entities;
using CallCenter.ToolsEF.UnitOfWork;
using Encryptacion.Interface;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using MimeKit.Text;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Cms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CallCenter.BLL.Services
{
    public class IncidenciaService:IIncidenciaService
    {
        private readonly IUnitOfWork _uw;
        private readonly AppDbContext _context;
        private readonly IDesencryptacionService _desencryptacionService;
        private readonly IConfiguration _config;

        public IncidenciaService(IUnitOfWork uw, IDesencryptacionService desencryptacionService, IConfiguration config, AppDbContext context)
        {
            _uw = uw;
            _context = context;
            _desencryptacionService = desencryptacionService;
            _config= config;
        }

        public async Task<Pagination<List<IncidenciaDTOs>>> GetIncidencias(PaginacionIncidenciasDTOs valuesDTOs,int UserId)
        {
            try
            {
                int totalRegistros = 0;

                var param = new[]
                {
                     new SqlParameter("@PageNumber", valuesDTOs.PageNumber),
                     new SqlParameter("@PageSize", valuesDTOs.PageSize),
                     new SqlParameter("@Nombre", valuesDTOs.Nombre),
                     new SqlParameter("@ApellidoPaterno", valuesDTOs.ApellidoPaterno),
                     new SqlParameter("@ApellidoMaterno", valuesDTOs.ApellidoMaterno),
                     new SqlParameter("@FechaInicio", valuesDTOs.FechaInicio ?? (object)DBNull.Value),
                     new SqlParameter("@Prioridad", valuesDTOs.Prioridad),
                     new SqlParameter("@Sucursal", valuesDTOs.Sucursal),
                     new SqlParameter("@Estatus", valuesDTOs.Estatus),
                     new SqlParameter("@UserId", UserId)

                };                
                
                var incidencias = await _uw.Incidencia.ExecuteStoredProcedureAsync("EXEC uspGetIncidencias @PageNumber,@PageSize,@Nombre,@ApellidoPaterno,@ApellidoMaterno,@FechaInicio,@Prioridad,@Sucursal,@Estatus,@UserId", param);

                var lista = incidencias.Select(incidencia =>
                {
                    totalRegistros = incidencia.TotalRegistros;

                    return new IncidenciaDTOs
                    {
                        IdIncidencia = incidencia.IdIncidencia,
                        NoCliente = incidencia.NoCliente,
                        Persona = incidencia.Persona,
                        EsCliente = incidencia.EsCliente,
                        Folio = incidencia.Folio,
                        IncidenciaDetalle = incidencia.IncidenciaDetalle,
                        FechaInicio = incidencia.FechaInicio,
                        FechaFin = incidencia.FechaFin,
                        Da = incidencia.Da,
                        IdResponsable = incidencia.IdResponsable,
                        NombreResponsable = incidencia.NombreResponsable,
                        Prioridad = incidencia.Prioridad,
                        IdPrioridad = incidencia.IdPrioridad,
                        Estatus = incidencia.Estatus,
                        IdEstatus = incidencia.IdEstatus,
                        Categoria = incidencia.Categoria
                    };
                }).ToList();

                int totalPages = (int)Math.Ceiling((double)totalRegistros / valuesDTOs.PageSize);
                int from = totalRegistros > 0 ? ((valuesDTOs.PageNumber - 1) * valuesDTOs.PageSize) + 1 : 0;

                return new Pagination<List<IncidenciaDTOs>>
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
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }

        }

        public async Task<List<GraficaIncidenciaDTOs>> GetGraficaIncidencia(FiltrosDashboardDTOs valuesDTOs,int IdUser)
        {
            try
            {
                var parametros = new List<SqlParameter>
                  {
                    new SqlParameter("@UserId", IdUser),
                    new SqlParameter("@FechaInicio", valuesDTOs.FechaInicio ?? (object)DBNull.Value),
                     new SqlParameter("@FechaFin", valuesDTOs.FechaFin ?? (object)DBNull.Value),

                };

                var graficaIncidencias = new List<GraficaIncidenciaDTOs>();

                await using (var dataGraficadata = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspGetGraficaIncidencia", parametros))
                {
                   

                    while (await dataGraficadata.ReadAsync())
                    {
                        graficaIncidencias.Add(new GraficaIncidenciaDTOs
                        {
                            Fecha = dataGraficadata.GetDateTime(dataGraficadata.GetOrdinal("Fecha")),
                            Dia = dataGraficadata.GetInt32(dataGraficadata.GetOrdinal("Dia")),
                            Mes = dataGraficadata.GetString(dataGraficadata.GetOrdinal("Mes")),
                            Estatus = dataGraficadata.GetString(dataGraficadata.GetOrdinal("Estatus")),
                            Total = dataGraficadata.GetInt32(dataGraficadata.GetOrdinal("Total")),
                        });

                    }

                    return graficaIncidencias;
                       /* return dataGrafica.Select(grafica => new GraficaIncidenciaDTOs
                    {
                        Fecha = grafica.Fecha,
                        Dia = grafica.Dia,
                        Mes = grafica.Mes,
                        Estatus = grafica.Estatus,
                        Total = grafica.Total

                    }).ToList();*/
                }

               // var dataGrafica = await _uw.GraficaIncidencia.ExecuteStoredProcedureAsync("EXEC uspGetGraficaIncidencia", parametros);

                

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de la grafica: " + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<CreateIncidenciaDTOs> AddIncidencia(CreateIncidenciaDTOs valuesDTOs, List<IFormFile> archivos,int userId)
        {
            try
            {

                CreateIncidenciaDTOs addIncidencia = new CreateIncidenciaDTOs();

                var agentesAsignados = JsonConvert.SerializeObject(valuesDTOs.DatosAgenteAsignado);
                var seguimientos = JsonConvert.SerializeObject(valuesDTOs.DatosSeguimientos);
                var verificacion = JsonConvert.SerializeObject(valuesDTOs.DatosVerificacion);
                var datosPersonales = JsonConvert.SerializeObject(valuesDTOs.DatosPersonales);

                var parametros = new List<SqlParameter>
                  {
                     new SqlParameter("@AgentesAsignados", agentesAsignados),
                     new SqlParameter("@Seguimientos", seguimientos),
                     new SqlParameter("@DatosPersonales", datosPersonales),
                     new SqlParameter("@Verificacion", verificacion),
                     new SqlParameter("@NoCliente", valuesDTOs.DatosPersonales.NoCliente),
                     new SqlParameter("@NoResponsable", valuesDTOs.DatosIncidencia.Responsable.Trim()),
                     new SqlParameter("@NoCategoria", valuesDTOs.DatosIncidencia.Categoria),
                     new SqlParameter("@NoPrioridad", valuesDTOs.DatosIncidencia.Prioridad),
                      new SqlParameter("@NoEstatus", valuesDTOs.DatosIncidencia.Estatus),
                     new SqlParameter("@DetalleIncidencia", valuesDTOs.DatosIncidencia.DescripcionIncidencia),
                     new SqlParameter("@Solucion", valuesDTOs.DatosIncidencia.Acuerdo),
                     new SqlParameter("@Compromiso", valuesDTOs.DatosIncidencia.Compromiso),
                     new SqlParameter("@Satisfaccion", valuesDTOs.DatosIncidencia.Satisfaccion),
                     new SqlParameter("@AnalisisOrigen", valuesDTOs.DatosIncidencia.AnalisisOrigen),
                     new SqlParameter("@FechaInicio", valuesDTOs.DatosIncidencia.FechaInicio),
                     new SqlParameter("@HoraInicio", valuesDTOs.DatosIncidencia.HoraInicio),
                     new SqlParameter("@FechaFin", valuesDTOs.DatosIncidencia.FechaFin),
                     new SqlParameter("@HoraFin", valuesDTOs.DatosIncidencia.HoraFin),
                     new SqlParameter("@EsCliente", valuesDTOs.DatosPersonales.EsCliente),
                     new SqlParameter("@IdLlamadaCategoria", valuesDTOs.DatosIncidencia.MotivoLlamada),
                     new SqlParameter("@IdCasoCategoria", valuesDTOs.DatosIncidencia.Caso),
                     new SqlParameter("@IdHomologacionCategoria",valuesDTOs.DatosIncidencia.Homologacion),
                     new SqlParameter("@IdTipoMotivoAtraso",valuesDTOs.DatosIncidencia.TipoMotivoAtraso),
                     new SqlParameter("@MotivoAtraso", valuesDTOs.DatosIncidencia.MotivoAtraso),
                     new SqlParameter("@OtraLlamada", valuesDTOs.DatosIncidencia.OtraLlamada),
                     new SqlParameter("@Usuario", userId)

                };

                var datosIncidencia = new DatosIncidenciaDTOs();
                var credito = new List<DatosCreditoDTOs>();
                var seguimientosIncidencia = new List<DatosSeguimientoDTOs>();
                var persona = new DatosPersonalesEnviosEmailDTOs();// new List<DatosPersonalesDTOs>();
                var asignacionIncidenciaEnviada = new List<DatosAgenteAsignadoDTOs>();

                await using (var data = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspAddIncidencia", parametros))
                {
                    var correosAsignacion = new List<CorreosAsignacion>();
                  

                    while (await data.ReadAsync())
                    {
                        datosIncidencia.IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia"));
                        datosIncidencia.Folio = data.GetString(data.GetOrdinal("Folio"));
                        datosIncidencia.Acuerdo = data.GetString(data.GetOrdinal("Acuerdo"));
                        datosIncidencia.Responsable = data.GetString(data.GetOrdinal("Responsable"));
                        datosIncidencia.NombreResponsable = data.GetString(data.GetOrdinal("NombreResponsable"));
                        datosIncidencia.Categoria = data.GetInt32(data.GetOrdinal("Categoria"));
                        datosIncidencia.Compromiso = data.GetString(data.GetOrdinal("Compromiso"));
                        datosIncidencia.Satisfaccion = data.GetString(data.GetOrdinal("Satisfaccion"));
                        datosIncidencia.Estatus = data.GetInt32(data.GetOrdinal("Estatus"));
                        datosIncidencia.FechaFin = data.GetString(data.GetOrdinal("FechaFin"));
                        datosIncidencia.FechaInicio = data.GetString(data.GetOrdinal("FechaInicio"));
                        datosIncidencia.HoraFin = data.GetString(data.GetOrdinal("HoraFin"));
                        datosIncidencia.HoraInicio = data.GetString(data.GetOrdinal("HoraInicio"));
                        datosIncidencia.DescripcionIncidencia = data.GetString(data.GetOrdinal("DescripcionIncidencia"));
                        datosIncidencia.AnalisisOrigen = data.GetString(data.GetOrdinal("AnalisisOrigen"));
                        datosIncidencia.Prioridad = data.GetInt32(data.GetOrdinal("Prioridad"));
                        datosIncidencia.TipoCategoria = data.GetString(data.GetOrdinal("TipoCategoria"));

                    }
                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        seguimientosIncidencia.Add(new DatosSeguimientoDTOs
                        {
                            IdSeguimiento = data.GetInt32(data.GetOrdinal("IdSeguimiento")),
                            IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia")),
                            FechaRegistro = data.GetDateTime(data.GetOrdinal("FechaRegistro")),
                            Descripcion = data.GetString(data.GetOrdinal("Descripcion"))//,
                            //TipoSeguimiento = data.GetInt32(data.GetOrdinal("TipoSeguimiento")),
                        });
                    }

                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        persona.Persona = data.GetString(data.GetOrdinal("Persona"));
                        persona.Prioridad = data.GetString(data.GetOrdinal("Prioridad"));
                        persona.Estatus = data.GetString(data.GetOrdinal("Estatus"));
                        persona.Sucursal = data.GetString(data.GetOrdinal("Sucursal"));

                    }

                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        asignacionIncidenciaEnviada.Add(new DatosAgenteAsignadoDTOs
                        {
                            IdAsignacionEnviada = data.GetInt32(data.GetOrdinal("IdAsignacionEnviada")),

                            IdAsignacionIncidencia = data.GetInt32(data.GetOrdinal("IdAsignacionIncidencia")),
                            IdAgente = data.GetString(data.GetOrdinal("IdAgente")),
                            Email = data.GetString(data.GetOrdinal("Email")),
                            NombreAgente = data.GetString(data.GetOrdinal("NombreAgente")),
                            Puesto = data.GetString(data.GetOrdinal("Puesto")),
                            IdTipoEnvio = data.GetInt32(data.GetOrdinal("IdTipoEnvio")),
                            TipoEnvio = data.GetString(data.GetOrdinal("TipoEnvio"))
                        });
                    }

                }

                var fecha = DateTime.UtcNow;
                string IdMessageOrigin = "";
                string fechaSeguimiento = "N/A";
                if(seguimientosIncidencia.Count > 0)
                 fechaSeguimiento  = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                                        .ToTitleCase(seguimientosIncidencia[0].FechaRegistro.ToString("dd 'de' MMMM, yyyy", new System.Globalization.CultureInfo("es-MX")));

                if (datosIncidencia != null)
                {

                    if (datosIncidencia.IdIncidencia > 0)
                    {
                        //Registramos los Agentes Asignados
                        string email_config = await ObtenerConfiguracionGeneral("EMAIL_CALLCENTER");

                        string password_config = await ObtenerConfiguracionGeneral("PASS_EMAIL_CALLCENTER");

                        string template_config = await ObtenerConfiguracionGeneral("NUEVA_INCIDENCIA_TEMPLATE");

                        string smtp_config = await ObtenerConfiguracionGeneral("SMTP_EMAIL_CALLCENTER");  

                        int puerto_config = Convert.ToInt32(await ObtenerConfiguracionGeneral("PUERTO_EMAIL_CALLCENTER"));  

                        if (email_config.Length <= 0 || password_config.Length <= 0 || template_config.Length <= 0)
                        {
                            throw new ExceptionError("Tuvimos un problema al cargar las configuraciones del correo ", null, HttpStatusCode.Found);
                        }
                        else
                        {
                            string key = _config["ConfigSecret:Key"];
                            email_config = _desencryptacionService.DesencryptarValor(email_config, key);
                            password_config = _desencryptacionService.DesencryptarValor(password_config, key);
                        }

                        if (asignacionIncidenciaEnviada.Count > 0)
                        {
                            string estado = "ENVIADO";
                            string errorMensaje = "";

                            string templateBase = template_config.Replace("FolioText", datosIncidencia.Folio);
                            templateBase = templateBase.Replace("CategoriaText", datosIncidencia.TipoCategoria);
                            templateBase = templateBase.Replace("PrioridadText", persona.Prioridad);
                            templateBase = templateBase.Replace("EstatusText", persona.Estatus);
                            templateBase = templateBase.Replace("SolicitanteText", persona.Persona);
                            templateBase = templateBase.Replace("SucursalText", persona.Sucursal);
                            templateBase = templateBase.Replace("ResponsableText", datosIncidencia.NombreResponsable);
                            templateBase = templateBase.Replace("FechaSeguimientoText", fechaSeguimiento);
                            templateBase = templateBase.Replace("DetalleText", datosIncidencia.DescripcionIncidencia);
                            templateBase = templateBase.Replace("FechaInicioText", datosIncidencia.FechaInicio + ' ' + datosIncidencia.HoraInicio);
                            templateBase = templateBase.Replace("FechaFinText", datosIncidencia.FechaFin + ' ' + datosIncidencia.HoraFin);
                            if (seguimientosIncidencia.Count > 0)
                                templateBase = templateBase.Replace("SeguimientoText", seguimientosIncidencia[0].Descripcion);
                            else
                                templateBase = templateBase.Replace("SeguimientoText", "N/A");

                            var email = new MimeMessage();
                       
                            email.From.Add(MailboxAddress.Parse(email_config));

                            // Destinatario PROD
                           // email.To.Add(MailboxAddress.Parse("fgarcia@grupoconserva.mx"));
                            email.To.Add(MailboxAddress.Parse("callcenter@grupoconserva.mx"));
                            foreach (var envioCorreo in asignacionIncidenciaEnviada)
                            {
                           
                                if (envioCorreo.IdTipoEnvio == 1)
                                   email.To.Add(MailboxAddress.Parse(envioCorreo.Email));
                                else if(envioCorreo.IdTipoEnvio==2)
                                   email.Cc.Add(MailboxAddress.Parse(envioCorreo.Email));                               

                            }
                            // Asunto
                            email.Subject = "[Folio #" + datosIncidencia.Folio + "]";
                            // Cuerpo del mensaje (Puede ser texto plano o HTML)
                            email.Body = new TextPart(TextFormat.Html)
                            {
                                Text = templateBase
                            };

                            // 2. Configurar el cliente SMTP de MailKit
                            using var smtp = new MailKit.Net.Smtp.SmtpClient();

                            try
                            {
                                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                                string idUnico = Guid.NewGuid().ToString();
                                email.MessageId = $"{idUnico}@conserva.com.mx";

                                await smtp.ConnectAsync(smtp_config, puerto_config, SecureSocketOptions.SslOnConnect);

                                await smtp.AuthenticateAsync(email_config, password_config);

                                // Enviar el correo
                                await smtp.SendAsync(email);

                                

                                IdMessageOrigin = email.MessageId;

                                Console.WriteLine("¡Correo enviado con éxito!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error al enviar el correo: {ex.Message}");
                            }
                            finally
                            {
                                // Desconectarse limpiamente del servidor
                                await smtp.DisconnectAsync(true);
                            }

                            foreach (var envioCorreo in asignacionIncidenciaEnviada)
                            {

                                var paramCorreo = new List<SqlParameter>
                                 {
                                    new SqlParameter("@IdAsignacionEnviada", envioCorreo.IdAsignacionEnviada),
                                     new SqlParameter("@IdAsignacionIncidencia", envioCorreo.IdAsignacionIncidencia),
                                     new SqlParameter("@Estado", estado),
                                     new SqlParameter("@MensajeError", errorMensaje),
                                     new SqlParameter("@Usuario", userId)

                                };

                                await using var enviado = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspEditAsignacionIncidenciaEnviada", paramCorreo);

                            }

                            var paramCorreoId = new List<SqlParameter>
                                 {
                                    new SqlParameter("@IdIncidencia",  datosIncidencia.IdIncidencia),
                                    new SqlParameter("@IdMessageEmail",  IdMessageOrigin),
                                };

                           
                            await using var idemail = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspEditIncidenciaIdMessageEmail", paramCorreoId);

                        }

           
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "ArchivosCallCenter");
                       
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var folderFolio = Path.Combine(Directory.GetCurrentDirectory(), "ArchivosCallCenter/" + datosIncidencia.Folio);

                        if (!Directory.Exists(folderFolio))
                            Directory.CreateDirectory(folderFolio);
                        //var rutasRelativas = new List<string>();
          
                        foreach (var archivo in archivos)
                        {

                            // Generar un nombre único si quieres evitar colisiones
                            var extencion = archivo.FileName.Split('.');
                            var nombreUnico = $"{datosIncidencia.Folio}_{archivo.FileName}";
                            var fileName = Path.GetFileName(nombreUnico);

                            // Ruta relativa que se guardará en la BD
                            var relativePath = Path.Combine("Archivos", fileName).Replace("\\", "/");
                            //rutasRelativas.Add(relativePath);

                            // Ruta completa donde se guardará físicamente
                            var filePath = Path.Combine(folderFolio, fileName);

                            // Guardar el archivo en disco
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await archivo.CopyToAsync(fileStream);
                            }


                            var paramArchivos = new List<SqlParameter>
                                 {
                                    new SqlParameter("@IdIncidencia", datosIncidencia.IdIncidencia ),
                                     new SqlParameter("@Nombre", nombreUnico),
                                     new SqlParameter("@Extencion", extencion[1]),
                                     new SqlParameter("@Tipo", archivo.ContentType),
                                     new SqlParameter("@NombreArchivo", nombreUnico),
                                     new SqlParameter("@Ruta", relativePath),
                                     new SqlParameter("@Usuario", userId)

                                };

                            await using var enviado = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspAddArchivo", paramArchivos);

                        }

                    }
                }
               
              return addIncidencia;

            }catch(Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }
        }

        public async Task<CreateIncidenciaDTOs> EditIncidencia(CreateIncidenciaDTOs valuesDTOs, List<IFormFile> archivos, int userId)
        {
            try
            {
                //Validamos primero que si existe es diferente el responsable y los agententes si no les enviamos el correo


                CreateIncidenciaDTOs addIncidencia = new CreateIncidenciaDTOs();

                var agentesAsignados = JsonConvert.SerializeObject(valuesDTOs.DatosAgenteAsignado);
                var seguimientos = JsonConvert.SerializeObject(valuesDTOs.DatosSeguimientos);
                var verificacion = JsonConvert.SerializeObject(valuesDTOs.DatosVerificacion);
                var datosPersonales = JsonConvert.SerializeObject(valuesDTOs.DatosPersonales);
                var evidencias =  JsonConvert.SerializeObject(valuesDTOs.DatosEvidencias);

                var parametros = new List<SqlParameter>
                  {
                     new SqlParameter("@AgentesAsignados", agentesAsignados),
                     new SqlParameter("@Seguimientos", seguimientos),
                     new SqlParameter("@DatosPersonales", datosPersonales),
                     new SqlParameter("@Verificacion", verificacion),
                     new SqlParameter("@Evidencias", evidencias),
                     new SqlParameter("@IdIncidencia",valuesDTOs.DatosIncidencia.IdIncidencia),
                     new SqlParameter("@NoCliente", valuesDTOs.DatosPersonales.NoCliente),
                     new SqlParameter("@NoResponsable", valuesDTOs.DatosIncidencia.Responsable),
                     new SqlParameter("@NoCategoria", valuesDTOs.DatosIncidencia.Categoria),
                     new SqlParameter("@NoPrioridad", valuesDTOs.DatosIncidencia.Prioridad),
                      new SqlParameter("@NoEstatus", valuesDTOs.DatosIncidencia.Estatus),
                     new SqlParameter("@DetalleIncidencia", valuesDTOs.DatosIncidencia.DescripcionIncidencia),
                     new SqlParameter("@Solucion", valuesDTOs.DatosIncidencia.Acuerdo),
                     new SqlParameter("@Compromiso", valuesDTOs.DatosIncidencia.Compromiso),
                     new SqlParameter("@Satisfaccion", valuesDTOs.DatosIncidencia.Satisfaccion),
                     new SqlParameter("@AnalisisOrigen", valuesDTOs.DatosIncidencia.AnalisisOrigen),
                     new SqlParameter("@FechaInicio", valuesDTOs.DatosIncidencia.FechaInicio),
                     new SqlParameter("@HoraInicio", valuesDTOs.DatosIncidencia.HoraInicio),
                     new SqlParameter("@FechaFin", valuesDTOs.DatosIncidencia.FechaFin),
                     new SqlParameter("@HoraFin", valuesDTOs.DatosIncidencia.HoraFin),
                     new SqlParameter("@EsCliente", valuesDTOs.DatosPersonales.EsCliente),
                     new SqlParameter("@IdLlamadaCategoria", valuesDTOs.DatosIncidencia.MotivoLlamada),
                     new SqlParameter("@IdCasoCategoria", valuesDTOs.DatosIncidencia.Caso),
                     new SqlParameter("@IdHomologacionCategoria", valuesDTOs.DatosIncidencia.Homologacion),
                     new SqlParameter("@IdTipoMotivoAtraso", valuesDTOs.DatosIncidencia.TipoMotivoAtraso),
                     new SqlParameter("@MotivoAtraso", valuesDTOs.DatosIncidencia.MotivoAtraso),
                     new SqlParameter("@OtraLlamada", valuesDTOs.DatosIncidencia.OtraLlamada),
                     new SqlParameter("@Usuario", userId)

                };

                var datosIncidencia = new DatosIncidenciaDTOs();
                var credito = new List<DatosCreditoDTOs>();
                var seguimientosIncidencia = new List<DatosSeguimientoDTOs>();
                var persona = new DatosPersonalesEnviosEmailDTOs();
                var asignacionIncidenciaEnviada = new List<DatosAgenteAsignadoDTOs>();

                await using (var data = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspEditIncidencia", parametros))
                {
                    var correosAsignacion = new List<CorreosAsignacion>();


                    while (await data.ReadAsync())
                    {
                        datosIncidencia.IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia"));
                        datosIncidencia.Folio = data.GetString(data.GetOrdinal("Folio"));
                        datosIncidencia.Acuerdo = data.GetString(data.GetOrdinal("Acuerdo"));
                        datosIncidencia.Responsable = data.GetString(data.GetOrdinal("Responsable"));
                        datosIncidencia.NombreResponsable = data.GetString(data.GetOrdinal("NombreResponsable"));
                        datosIncidencia.Categoria = data.GetInt32(data.GetOrdinal("Categoria"));
                        datosIncidencia.Compromiso = data.GetString(data.GetOrdinal("Compromiso"));
                        datosIncidencia.Satisfaccion = data.GetString(data.GetOrdinal("Satisfaccion"));
                        datosIncidencia.Estatus = data.GetInt32(data.GetOrdinal("Estatus"));
                        datosIncidencia.CodigoEstatus = data.GetString(data.GetOrdinal("CodigoEstatus"));
                        datosIncidencia.FechaFin = data.GetString(data.GetOrdinal("FechaFin"));
                        datosIncidencia.FechaInicio = data.GetString(data.GetOrdinal("FechaInicio"));
                        datosIncidencia.HoraFin = data.GetString(data.GetOrdinal("HoraFin"));
                        datosIncidencia.HoraInicio = data.GetString(data.GetOrdinal("HoraInicio"));
                        datosIncidencia.DescripcionIncidencia = data.GetString(data.GetOrdinal("DescripcionIncidencia"));
                        datosIncidencia.AnalisisOrigen = data.GetString(data.GetOrdinal("AnalisisOrigen"));
                        datosIncidencia.Prioridad = data.GetInt32(data.GetOrdinal("Prioridad"));
                        datosIncidencia.TipoCategoria = data.GetString(data.GetOrdinal("TipoCategoria"));
                        datosIncidencia.IdMessageEmail = data.GetString(data.GetOrdinal("IdMessageEmail"));
                        datosIncidencia.FechaFinalizacion = data.GetDateTime(data.GetOrdinal("FechaFinalizacion"));
                        datosIncidencia.CambioResponsable = data.GetString(data.GetOrdinal("CambioResponsable"));
                        datosIncidencia.EmailResponsable = data.GetString(data.GetOrdinal("EmailResponsable"));
                    }
                     await data.NextResultAsync();

                    if (data.HasRows)
                    {
                        while (await data.ReadAsync())
                        {
                            seguimientosIncidencia.Add(new DatosSeguimientoDTOs
                            {
                                IdSeguimiento = data.GetInt32(data.GetOrdinal("IdSeguimiento")),
                                IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia")),
                                FechaRegistro = data.GetDateTime(data.GetOrdinal("FechaRegistro")),
                                Descripcion = data.GetString(data.GetOrdinal("Descripcion")),
                                //TipoSeguimiento = data.GetInt32(data.GetOrdinal("TipoSeguimiento")),
                            });
                        }
                    }
                     
                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        persona.Persona = data.GetString(data.GetOrdinal("Persona"));
                        persona.Prioridad = data.GetString(data.GetOrdinal("Prioridad"));
                        persona.Estatus = data.GetString(data.GetOrdinal("Estatus"));
                        persona.Sucursal = data.GetString(data.GetOrdinal("Sucursal"));
                    }
                    
                    await data.NextResultAsync();
                    if (data.HasRows)
                    {
                        while (await data.ReadAsync())
                        {
                            asignacionIncidenciaEnviada.Add(new DatosAgenteAsignadoDTOs
                            {
                                IdAsignacionEnviada = data.GetInt32(data.GetOrdinal("IdAsignacionEnviada")),

                                IdAsignacionIncidencia = data.GetInt32(data.GetOrdinal("IdAsignacionIncidencia")),
                                IdAgente = data.GetString(data.GetOrdinal("IdAgente")),
                                Email = data.GetString(data.GetOrdinal("Email")),
                                NombreAgente = data.GetString(data.GetOrdinal("NombreAgente")),
                                Puesto = data.GetString(data.GetOrdinal("Puesto")),
                                IdTipoEnvio = data.GetInt32(data.GetOrdinal("IdTipoEnvio")),
                                TipoEnvio = data.GetString(data.GetOrdinal("TipoEnvio"))

                            });
                        }
                    }
                       

                }


                var fecha = DateTime.UtcNow;
                string fechaSeguimiento = "N/A";
                string fechaFinalizacion = "";
                
                if(seguimientosIncidencia.Count > 0)
                fechaSeguimiento = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                                       .ToTitleCase(seguimientosIncidencia[0].FechaRegistro.ToString("dd 'de' MMMM, yyyy", new System.Globalization.CultureInfo("es-MX")));


                if (datosIncidencia != null)
                {

                    if (datosIncidencia.IdIncidencia > 0)
                    {
                        foreach( var agente in valuesDTOs.DatosAgenteAsignado)
                        {
                            if (agente.IdAsignacionEnviada == 0)
                            {
                         
                                ReenviarEmailDTOs reenviarhistorial = new ReenviarEmailDTOs();
                                reenviarhistorial.IdIncidencia = datosIncidencia.IdIncidencia;
                                reenviarhistorial.IdAsignacionEnviada = 0;
                                reenviarhistorial.IdTipoEnvio = agente.IdTipoEnvio;
                                reenviarhistorial.IdSeguimiento = seguimientosIncidencia.Count > 0 ? seguimientosIncidencia[0].IdSeguimiento : 0;
                                reenviarhistorial.Email = agente.Email;// "fgarcia@grupoconserva.mx";//agente.Email// datosIncidencia.EmailResponsable;

                                bool envio = await ReenviarEmail(reenviarhistorial, userId);
                            }
                        }

                        if(datosIncidencia.CambioResponsable == "SI" && datosIncidencia.EmailResponsable != "")
                        {
                            
                            ReenviarEmailDTOs reenviarhistorial = new ReenviarEmailDTOs();
                            reenviarhistorial.IdIncidencia = datosIncidencia.IdIncidencia;
                            reenviarhistorial.IdAsignacionEnviada = 0;
                            reenviarhistorial.IdTipoEnvio = 1;
                            reenviarhistorial.IdSeguimiento = seguimientosIncidencia.Count > 0 ? seguimientosIncidencia[0].IdSeguimiento : 0;
                            reenviarhistorial.Email = datosIncidencia.EmailResponsable;// ;

                            bool envio = await ReenviarEmail(reenviarhistorial, userId);
                        }
                
                        //Registramos los Agentes Asignados
                        if (asignacionIncidenciaEnviada.Count > 0 || datosIncidencia.CodigoEstatus == "FINALIZADO")
                        {
                            string templete_name = "NUEVO_SEGUIMIENTO_TEMPLATE";

                            if (datosIncidencia.CodigoEstatus == "FINALIZADO")
                            {
                                fechaFinalizacion = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                                      .ToTitleCase(datosIncidencia.FechaFinalizacion.ToString("dd 'de' MMMM, yyyy", new System.Globalization.CultureInfo("es-MX")));

                                templete_name = "INCIDENCIA_FINALIZADA_TEMPLATE";

                            }
                            

                            string email_config = await ObtenerConfiguracionGeneral("EMAIL_CALLCENTER");

                            string password_config = await ObtenerConfiguracionGeneral("PASS_EMAIL_CALLCENTER");

                            string template_config =  await ObtenerConfiguracionGeneral(templete_name);

                            string smtp_config = await ObtenerConfiguracionGeneral("SMTP_EMAIL_CALLCENTER");

                            int puerto_config = Convert.ToInt32(await ObtenerConfiguracionGeneral("PUERTO_EMAIL_CALLCENTER"));

                            if (email_config.Length <= 0 || password_config.Length <= 0 || template_config.Length <= 0)
                            {
                                throw new ExceptionError("Tuvimos un problema al cargar las configuraciones del correo ", null, HttpStatusCode.Found);
                            }
                            else
                            {
                                string key = _config["ConfigSecret:Key"];
                                email_config = _desencryptacionService.DesencryptarValor(email_config, key);
                                password_config = _desencryptacionService.DesencryptarValor(password_config, key);
                            }

                            string estado = "ENVIADO";
                            string errorMensaje = "";


                            string IdMessageOrigin = "";

                            string templateBase = template_config.Replace("FolioText", System.Net.WebUtility.HtmlEncode(datosIncidencia.Folio ?? string.Empty));
                            templateBase = templateBase.Replace("CategoriaText", System.Net.WebUtility.HtmlEncode(datosIncidencia.TipoCategoria ?? string.Empty));
                            templateBase = templateBase.Replace("PrioridadText", System.Net.WebUtility.HtmlEncode(persona.Prioridad ?? string.Empty));
                            templateBase = templateBase.Replace("EstatusText", System.Net.WebUtility.HtmlEncode(persona.Estatus ?? string.Empty));
                            templateBase = templateBase.Replace("SolicitanteText", System.Net.WebUtility.HtmlEncode(persona.Persona ?? string.Empty));
                            templateBase = templateBase.Replace("SucursalText", System.Net.WebUtility.HtmlEncode(persona.Sucursal ?? string.Empty));
                            templateBase = templateBase.Replace("ResponsableText", System.Net.WebUtility.HtmlEncode(datosIncidencia.NombreResponsable ?? string.Empty));
                            templateBase = templateBase.Replace("FechaSeguimientoText", System.Net.WebUtility.HtmlEncode(fechaSeguimiento ?? string.Empty));
                            if(datosIncidencia.CodigoEstatus == "FINALIZADO")
                                templateBase = templateBase.Replace("FechaFinalizacionText", System.Net.WebUtility.HtmlEncode(fechaFinalizacion ?? string.Empty));
                            templateBase = templateBase.Replace("DetalleText", System.Net.WebUtility.HtmlEncode(datosIncidencia.DescripcionIncidencia ?? string.Empty ));
                            templateBase = templateBase.Replace("FechaInicioText", System.Net.WebUtility.HtmlEncode(datosIncidencia.FechaInicio ?? string.Empty) + ' ' + System.Net.WebUtility.HtmlEncode(datosIncidencia.HoraInicio ?? string.Empty));
                            templateBase = templateBase.Replace("FechaFinText", System.Net.WebUtility.HtmlEncode(datosIncidencia.FechaFin ?? string.Empty) + ' ' + System.Net.WebUtility.HtmlEncode(datosIncidencia.HoraFin ?? string.Empty));
                            if (seguimientosIncidencia.Count > 0)
                                templateBase = templateBase.Replace("SeguimientoText", seguimientosIncidencia[0].Descripcion);
                            else
                                templateBase = templateBase.Replace("SeguimientoText", "N/A");


                            var email = new MimeMessage();

                            email.From.Add(MailboxAddress.Parse(email_config));

                            email.To.Clear();
                            email.Cc.Clear();

                            // Destinatario PROD
                            email.To.Add(MailboxAddress.Parse("callcenter@grupoconserva.mx"));//simulando callcenter
                            //email.To.Add(MailboxAddress.Parse("garcia.toledo.fabian@gmail.com"));//responsable
                            foreach (var envioCorreo in asignacionIncidenciaEnviada)
                            {
                               
                                if (envioCorreo.IdTipoEnvio == 1)
                                    email.To.Add(MailboxAddress.Parse(envioCorreo.Email));
                                else if (envioCorreo.IdTipoEnvio == 2)
                                    email.Cc.Add(MailboxAddress.Parse(envioCorreo.Email));//agnenta agregdoa
                            }
                            

                            // Asunto
                            email.Subject = "[Folio #" + datosIncidencia.Folio + "]" ;

                            // Si en la BD lo guardaste solo como el texto, le agregamos los <>
                            string formatoId = datosIncidencia.IdMessageEmail.StartsWith("<") ? datosIncidencia.IdMessageEmail : $"<{datosIncidencia.IdMessageEmail}>";

                            //REferencias
                            string formatoInReplyTo = "";
                            string formatoReferences = "";

                            if (!string.IsNullOrEmpty(datosIncidencia.IdMessageEmail))
                            {
                                // 2. Separamos la cadena por comas para obtener cada ID individual
                                var listaIds = datosIncidencia.IdMessageEmail.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                                var idsFormateados = new List<string>();

                                foreach (var id in listaIds)
                                {
                                    string idLimpio = id.Trim();

                                    // Nos aseguramos de que cada ID tenga sus signos < >
                                    if (!idLimpio.StartsWith("<")) idLimpio = "<" + idLimpio;
                                    if (!idLimpio.EndsWith(">")) idLimpio = idLimpio + ">";

                                    idsFormateados.Add(idLimpio);
                                }

                                // 3. El InReplyTo DEBE ser estrictamente EL ÚLTIMO mensaje de la cadena
                                if (idsFormateados.Count > 0)
                                {
                                    formatoInReplyTo = idsFormateados[idsFormateados.Count - 1];
                                }

                                // 4. El References DEBE ser TODOS los IDs separados por un ESPACIO EN BLANCO (no por comas)
                                // Ejemplo resultante: " "
                                formatoReferences = string.Join(" ", idsFormateados);
                            }
                            //finreferencias
                            if (!string.IsNullOrEmpty(formatoInReplyTo))
                            {
                                email.Headers.Remove(HeaderId.InReplyTo);
                                email.Headers.Add(HeaderId.InReplyTo, formatoInReplyTo);
                            }

                            if (!string.IsNullOrEmpty(formatoReferences))
                            {
                                email.Headers.Remove(HeaderId.References);
                                email.Headers.Add(HeaderId.References, formatoReferences);
                            }

                            /*email.Headers.Remove(HeaderId.InReplyTo);
                            email.Headers.Add(HeaderId.InReplyTo, formatoId);

                            // References debe contener el ID al que responde
                            email.Headers.Remove(HeaderId.References);
                            email.Headers.Add(HeaderId.References, formatoId);

                            */
                            // Cuerpo del mensaje (Puede ser texto plano o HTML)
                            email.Body = new TextPart(TextFormat.Html)
                            {
                                Text = templateBase
                            };

                            // 2. Configurar el cliente SMTP de MailKit
                            using var smtp = new MailKit.Net.Smtp.SmtpClient();

                            try
                            {
                                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                                string idUnico = Guid.NewGuid().ToString();
                                email.MessageId = $"{idUnico}@conserva.com.mx";

                                await smtp.ConnectAsync(smtp_config, puerto_config, SecureSocketOptions.SslOnConnect);

                                await smtp.AuthenticateAsync(email_config, password_config);

                                // Enviar el correo
                                await smtp.SendAsync(email);

                                IdMessageOrigin = email.MessageId;

                                Console.WriteLine("¡Correo enviado con éxito!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error al enviar el correo: {ex.Message}");
                            }
                            finally
                            {
                                // Desconectarse limpiamente del servidor
                                await smtp.DisconnectAsync(true);
                            }

                            var paramCorreoId = new List<SqlParameter>
                                 {
                                    new SqlParameter("@IdIncidencia",  datosIncidencia.IdIncidencia),
                                    new SqlParameter("@IdMessageEmail",  IdMessageOrigin),
                                };


                            await using var idemail = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspEditIncidenciaIdMessageEmail", paramCorreoId);



                            foreach (var envioCorreo in asignacionIncidenciaEnviada)
                            {

                                var paramCorreo = new List<SqlParameter>
                                 {
                                    new SqlParameter("@IdAsignacionEnviada", envioCorreo.IdAsignacionEnviada),
                                     new SqlParameter("@IdAsignacionIncidencia", envioCorreo.IdAsignacionIncidencia),
                                     new SqlParameter("@Estado", estado),
                                     new SqlParameter("@MensajeError", errorMensaje),
                                     new SqlParameter("@Usuario", userId)

                                };

                                await using var enviado = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspEditAsignacionIncidenciaEnviada", paramCorreo);

                               
                            }
                        }

                        //QUITAR solo cuando falle el correo
                        /*if (datosIncidencia.IdIncidencia ==15)
                        {
                            //Registramos los Agentes Asignados
                            string email_config = await ObtenerConfiguracionGeneral("EMAIL_CALLCENTER");

                            string password_config = await ObtenerConfiguracionGeneral("PASS_EMAIL_CALLCENTER");

                            string template_config = await ObtenerConfiguracionGeneral("NUEVA_INCIDENCIA_TEMPLATE");

                            string smtp_config = await ObtenerConfiguracionGeneral("SMTP_EMAIL_CALLCENTER");

                            int puerto_config = Convert.ToInt32(await ObtenerConfiguracionGeneral("PUERTO_EMAIL_CALLCENTER"));

                            if (email_config.Length <= 0 || password_config.Length <= 0 || template_config.Length <= 0)
                            {
                                throw new ExceptionError("Tuvimos un problema al cargar las configuraciones del correo ", null, HttpStatusCode.Found);
                            }
                            else
                            {
                                string key = _config["ConfigSecret:Key"];
                                email_config = _desencryptacionService.DesencryptarValor(email_config, key);
                                password_config = _desencryptacionService.DesencryptarValor(password_config, key);
                            }

                           
                                string estado = "ENVIADO";
                                string errorMensaje = "";

                                string templateBase = template_config.Replace("FolioText", datosIncidencia.Folio);
                                templateBase = templateBase.Replace("CategoriaText", datosIncidencia.TipoCategoria);
                                templateBase = templateBase.Replace("PrioridadText", persona.Prioridad);
                                templateBase = templateBase.Replace("EstatusText", persona.Estatus);
                                templateBase = templateBase.Replace("SolicitanteText", persona.Persona);
                                templateBase = templateBase.Replace("SucursalText", persona.Sucursal);
                                templateBase = templateBase.Replace("ResponsableText", datosIncidencia.NombreResponsable);
                                templateBase = templateBase.Replace("FechaSeguimientoText", fechaSeguimiento);
                                templateBase = templateBase.Replace("DetalleText", datosIncidencia.DescripcionIncidencia);
                                templateBase = templateBase.Replace("FechaInicioText", datosIncidencia.FechaInicio + ' ' + datosIncidencia.HoraInicio);
                                templateBase = templateBase.Replace("FechaFinText", datosIncidencia.FechaFin + ' ' + datosIncidencia.HoraFin);
                                if (seguimientosIncidencia.Count > 0)
                                    templateBase = templateBase.Replace("SeguimientoText", seguimientosIncidencia[0].Descripcion);
                                else
                                    templateBase = templateBase.Replace("SeguimientoText", "N/A");


                                var email = new MimeMessage();

                            email.From.Add(MailboxAddress.Parse(email_config));

                            // Destinatario PRO
                            email.To.Add(MailboxAddress.Parse("callcenter@grupoconserva.mx"));
                            //Copia                        
                           // emailNuevo.To.Add(MailboxAddress.Parse(asignacionIncidenciaEnviada.Email));


                            // Asunto
                            email.Subject = "[Folio #" + datosIncidencia.Folio + "]";

                            string formato = datosIncidencia.IdMessageEmail.StartsWith("<") ? datosIncidencia.IdMessageEmail : $"<{datosIncidencia.IdMessageEmail}>";

                            email.Headers.Remove(HeaderId.InReplyTo);
                            email.Headers.Add(HeaderId.InReplyTo, formato);

                            // References debe contener el ID al que responde
                            email.Headers.Remove(HeaderId.References);
                            email.Headers.Add(HeaderId.References, formato);

                            email.Body = new TextPart(TextFormat.Html)
                            {
                                Text = templateBase
                            };

                            // 2. Configurar el cliente SMTP de MailKit
                            using var smtpNueva = new MailKit.Net.Smtp.SmtpClient();

                            try
                            {
                                smtpNueva.ServerCertificateValidationCallback = (s, c, h, e) => true;

                                await smtpNueva.ConnectAsync(smtp_config, puerto_config, SecureSocketOptions.SslOnConnect);


                                await smtpNueva.AuthenticateAsync(email_config, password_config);

                                // Enviar el correo
                                await smtpNueva.SendAsync(email);
                                Console.WriteLine("¡Correo enviado con éxito!");
                                //result = true;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error al enviar el correo: {ex.Message}");
                            }
                            finally
                            {
                                // Desconectarse limpiamente del servidor
                                await smtpNueva.DisconnectAsync(true);
                            }
                        }*/
                        //var result = await _incidenciaService.GetGraficaIncidencia();
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "ArchivosCallCenter");

                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var folderFolio = Path.Combine(Directory.GetCurrentDirectory(), "ArchivosCallCenter/" + datosIncidencia.Folio);

                        if (!Directory.Exists(folderFolio))
                            Directory.CreateDirectory(folderFolio);

                        //var rutasRelativas = new List<string>();
                        // 3️⃣ Guardar cada archivo
                        foreach (var archivo in archivos)
                        {

                            // Generar un nombre único si quieres evitar colisiones
                            var extencion = archivo.FileName.Split('.');
                            var nombreUnico = $"{datosIncidencia.Folio}_{archivo.FileName}";
                            var fileName = Path.GetFileName(nombreUnico);

                            // Ruta relativa que se guardará en la BD
                            var relativePath = Path.Combine("Archivos", fileName).Replace("\\", "/");
                            //rutasRelativas.Add(relativePath);

                            // Ruta completa donde se guardará físicamente
                            var filePath = Path.Combine(folderFolio, fileName);

                            // Guardar el archivo en disco
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await archivo.CopyToAsync(fileStream);
                            }

                            var paramArchivos = new List<SqlParameter>
                                 {
                                    new SqlParameter("@IdIncidencia", datosIncidencia.IdIncidencia ),
                                     new SqlParameter("@Nombre", nombreUnico),
                                     new SqlParameter("@Extencion", extencion[1]),
                                     new SqlParameter("@Tipo", archivo.ContentType),
                                     new SqlParameter("@NombreArchivo", nombreUnico),
                                     new SqlParameter("@Ruta", relativePath),
                                     new SqlParameter("@Usuario", userId)

                                };

                            await using var enviado = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspAddArchivo", paramArchivos);

                        }

                    }
                }
                
                return addIncidencia;
            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }
        }

        public async Task<CreateIncidenciaDTOs> GetIncidenciasbyId(int IdIncidencia, int userId)
        {
            try
            {

                CreateIncidenciaDTOs incidencia = new CreateIncidenciaDTOs();



                var parametros = new List<SqlParameter>
                  {
                     new SqlParameter("@IdIncidencia", IdIncidencia)

                };

                var datosIncidencia = new DatosIncidenciaDTOs();
                var credito = new DatosCreditoDTOs();
                var seguimientosIncidencia = new List<DatosSeguimientoDTOs>();
                var verificacionIncidencia = new List<DatosVerificacionDTOs>();
                var persona = new DatosPersonalesDTOs();
                var asignacionIncidenciaEnviada = new List<DatosAgenteAsignadoDTOs>();
                var archivos = new List<DatosEvidenciasDTOs>();

                await using (var data = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspGetIncidenciabyId", parametros))
                {

                    while (await data.ReadAsync())
                    {
                        datosIncidencia.IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia"));
                        datosIncidencia.Folio = data.GetString(data.GetOrdinal("Folio"));
                        datosIncidencia.Acuerdo = data.GetString(data.GetOrdinal("Acuerdo"));
                        datosIncidencia.Responsable = data.GetString(data.GetOrdinal("Responsable"));
                        datosIncidencia.NombreResponsable = data.GetString(data.GetOrdinal("NombreResponsable"));
                        datosIncidencia.Categoria = data.GetInt32(data.GetOrdinal("Categoria"));
                        datosIncidencia.Compromiso = data.GetString(data.GetOrdinal("Compromiso"));
                        datosIncidencia.Satisfaccion = data.GetString(data.GetOrdinal("Satisfaccion"));
                        datosIncidencia.Estatus = data.GetInt32(data.GetOrdinal("Estatus"));
                        datosIncidencia.FechaFin = data.GetString(data.GetOrdinal("FechaFin"));
                        datosIncidencia.FechaInicio = data.GetString(data.GetOrdinal("FechaInicio"));
                        datosIncidencia.HoraFin = data.GetString(data.GetOrdinal("HoraFin"));
                        datosIncidencia.HoraInicio = data.GetString(data.GetOrdinal("HoraInicio"));
                        datosIncidencia.DescripcionIncidencia = data.GetString(data.GetOrdinal("DescripcionIncidencia"));
                        datosIncidencia.AnalisisOrigen = data.GetString(data.GetOrdinal("AnalisisOrigen"));
                        datosIncidencia.Prioridad = data.GetInt32(data.GetOrdinal("Prioridad"));
                        datosIncidencia.TipoCategoria = data.GetString(data.GetOrdinal("TipoCategoria"));
                        datosIncidencia.MotivoLlamada = data.GetInt32(data.GetOrdinal("IdLlamadaCategoria"));
                        datosIncidencia.Caso = data.GetInt32(data.GetOrdinal("IdCasoCategoria"));
                        //datosIncidencia.TipoHomologacion = data.GetInt32(data.GetOrdinal("IdTipoHomologacionCategoria"));
                        datosIncidencia.Homologacion = data.GetInt32(data.GetOrdinal("IdHomologacionCategoria"));
                        datosIncidencia.TipoMotivoAtraso = data.GetInt32(data.GetOrdinal("IdTipoMotivoAtraso"));
                        datosIncidencia.MotivoAtraso = data.GetString(data.GetOrdinal("MotivoAtraso"));
                        datosIncidencia.OtraLlamada = data.GetString(data.GetOrdinal("OtraLlamada"));
                    }
                     await data.NextResultAsync();

                     while (await data.ReadAsync())
                     {
                         seguimientosIncidencia.Add(new DatosSeguimientoDTOs
                         {
                             IdSeguimiento = data.GetInt32(data.GetOrdinal("IdSeguimiento")),
                             IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia")),
                             FechaRegistro = data.GetDateTime(data.GetOrdinal("FechaRegistro")),
                             Descripcion = data.GetString(data.GetOrdinal("Descripcion")),
                             //TipoSeguimiento = data.GetInt32(data.GetOrdinal("TipoSeguimiento")),
                             Registro = data.GetString(data.GetOrdinal("Registro")),
                             //Tipo = data.GetString(data.GetOrdinal("Tipo")),
                             Categoria = data.GetString(data.GetOrdinal("Categoria"))
                         });
                     }

                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        verificacionIncidencia.Add(new DatosVerificacionDTOs
                        {
                            IdVerificacion = data.GetInt32(data.GetOrdinal("IdVerificacion")),
                            IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia")),
                            DiaVerificacion = data.GetInt32(data.GetOrdinal("DiaVerificacion")),
                            Descripcion = data.GetString(data.GetOrdinal("Descripcion")),
                            FechaInicio = data.GetDateTime(data.GetOrdinal("FechaInicio")),
                            FechaFin = data.GetDateTime(data.GetOrdinal("FechaFin")),
                            Activo = data.GetBoolean(data.GetOrdinal("Activo"))
                        });
                    }

                    await data.NextResultAsync();

                     while (await data.ReadAsync())
                     {
                        persona.IdPersona = data.GetInt32(data.GetOrdinal("IdPersona"));
                             persona.IdDireccion = data.GetInt32(data.GetOrdinal("IdDireccion"));
                        persona.NoCliente = data.GetString(data.GetOrdinal("NoCliente"));
                        persona.Nombre = data.GetString(data.GetOrdinal("Nombre"));
                        persona.ApellidoPaterno = data.GetString(data.GetOrdinal("ApellidoPaterno"));
                        persona.ApellidoMaterno = data.GetString(data.GetOrdinal("ApellidoMaterno"));
                        persona.INE = data.GetString(data.GetOrdinal("INE"));

                        persona.FechaNacimiento = data.GetDateTime(data.GetOrdinal("FechaNacimiento"));
                        persona.Telefono = data.GetString(data.GetOrdinal("Telefono"));
                        persona.Curp = data.GetString(data.GetOrdinal("Curp"));
                        persona.Pais = data.GetString(data.GetOrdinal("Pais"));
                        persona.Estado = data.GetString(data.GetOrdinal("Estado"));
                        persona.Municipio = data.GetString(data.GetOrdinal("Municipio"));
                        persona.Localidad = data.GetString(data.GetOrdinal("Localidad"));
                        persona.Direccion = data.GetString(data.GetOrdinal("Direccion"));

                        persona.EsCliente = data.GetBoolean(data.GetOrdinal("EsCliente"));
                        persona.Sucursal = data.GetString(data.GetOrdinal("Sucursal"));
                        persona.ZonaFinanciera = data.GetString(data.GetOrdinal("ZonaFinanciera"));
                    }

                     await data.NextResultAsync();


                     while (await data.ReadAsync())
                     {
                            credito.Grupo = data.GetString(data.GetOrdinal("Grupo"));

                        credito.Ciclo = data.GetString(data.GetOrdinal("Ciclo"));
                        credito.Oficial = data.GetString(data.GetOrdinal("Oficial"));
                        credito.Sucursal = data.GetString(data.GetOrdinal("Sucursal"));
                    }
                    
                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        asignacionIncidenciaEnviada.Add(new DatosAgenteAsignadoDTOs
                        {
                            IdAsignacionEnviada = data.GetInt32(data.GetOrdinal("IdAsignacionEnviada")),

                            IdAsignacionIncidencia = data.GetInt32(data.GetOrdinal("IdAsignacionIncidencia")),
                            IdAgente = data.GetString(data.GetOrdinal("IdAgente")),
                            Email = data.GetString(data.GetOrdinal("Email")),
                            NombreAgente = data.GetString(data.GetOrdinal("NombreAgente")),
                            Sucursal = data.GetString(data.GetOrdinal("Sucursal")),
                            Puesto = data.GetString(data.GetOrdinal("Puesto")),
                            Activo = data.GetBoolean(data.GetOrdinal("Activo")),
                            EmailEnviado = data.GetBoolean(data.GetOrdinal("EmailEnviado")),
                            IdTipoEnvio = data.GetInt32(data.GetOrdinal("IdTipoEnvio")),
                            TipoEnvio = data.GetString(data.GetOrdinal("TipoEnvio"))
                        });
                    }

                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        

                        archivos.Add(new DatosEvidenciasDTOs
                        {

                            IdArchivo = data.GetInt32(data.GetOrdinal("IdArchivo")),

                            NombreArchivo = data.GetString(data.GetOrdinal("NombreArchivo")),
                            Tipo = data.GetString(data.GetOrdinal("Tipo")),
                            Ruta = data.GetString(data.GetOrdinal("Ruta")),
                            FechaRegistro = data.GetDateTime(data.GetOrdinal("FechaRegistro")),
                            Activo = data.GetBoolean(data.GetOrdinal("Activo"))
                        });
                    }

                    int i = 0;
                    foreach(var archivo in archivos)
                    {
                        //var path = Path.Combine(Directory.GetCurrentDirectory(), "ArchivosCallCenter",archivo.NombreArchivo);

                        var path = Path.Combine(Directory.GetCurrentDirectory(), "ArchivosCallCenter/" + datosIncidencia.Folio,archivo.NombreArchivo);

                        if (System.IO.File.Exists(path))
                        {
                            var bytes = System.IO.File.ReadAllBytes(path);
                            archivos[i].base64 = Convert.ToBase64String(bytes);
                        }

                        i++;
                    }

                }


                incidencia.DatosIncidencia = datosIncidencia;
                incidencia.DatosAgenteAsignado = asignacionIncidenciaEnviada;
                incidencia.DatosCredito = credito;
                incidencia.DatosSeguimientos = seguimientosIncidencia;
                incidencia.DatosPersonales = persona;
                incidencia.DatosEvidencias = archivos;
                incidencia.DatosVerificacion = verificacionIncidencia;

                return incidencia;

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }
        }

        public async Task<int> DeleteIncidencia(int IdIncidencia, int userId)
        {
            int result = 0;

            var parametros = new List<SqlParameter>
            {
                  new SqlParameter("@IdIncidencia",IdIncidencia),
                  new SqlParameter("@Usuario", userId)

            };

            await using (var data = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspDeleteIncidencia", parametros))
            {

                if (await data.ReadAsync())
                {
                    result = data.GetInt32(data.GetOrdinal("IdIncidencia"));

                }

            }

            return result;

        }

        public async Task<bool> ReenviarEmail(ReenviarEmailDTOs valuesDTOs, int userId)
        {
            try
            {

                bool result = false;

                var seguimientosIncidencia = new List<DatosSeguimientoDTOs>();
                var datosIncidencia = new DatosIncidenciaDTOs();
                var persona = new DatosPersonalesEnviosEmailDTOs();
                var asignacionIncidenciaEnviada = new DatosAgenteAsignadoDTOs();
                var configuraciones = new ConfiguracionesGenerales();

                var parametros = new List<SqlParameter>
                  {
                     new SqlParameter("@IdIncidencia", valuesDTOs.IdIncidencia),
                     new SqlParameter("@IdAsignacionEnviada", valuesDTOs.IdAsignacionEnviada),
                     new SqlParameter("@Email",valuesDTOs.Email),
                     new SqlParameter("@Usuario", userId),
                     new SqlParameter("@IdSeguimiento", valuesDTOs.IdSeguimiento)

                };

                await using (var data = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspEditReenviarEmailResponsable", parametros))
                {
                    

                    while (await data.ReadAsync())
                    {
                        datosIncidencia.IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia"));
                        datosIncidencia.Folio = data.GetString(data.GetOrdinal("Folio"));
                        datosIncidencia.Acuerdo = data.GetString(data.GetOrdinal("Acuerdo"));
                        datosIncidencia.Responsable = data.GetString(data.GetOrdinal("Responsable"));
                        datosIncidencia.NombreResponsable = data.GetString(data.GetOrdinal("NombreResponsable"));
                        datosIncidencia.Categoria = data.GetInt32(data.GetOrdinal("Categoria"));
                        datosIncidencia.Compromiso = data.GetString(data.GetOrdinal("Compromiso"));
                        datosIncidencia.Satisfaccion = data.GetString(data.GetOrdinal("Satisfaccion"));
                        datosIncidencia.Estatus = data.GetInt32(data.GetOrdinal("Estatus"));
                        datosIncidencia.FechaFin = data.GetString(data.GetOrdinal("FechaFin"));
                        datosIncidencia.FechaInicio = data.GetString(data.GetOrdinal("FechaInicio"));
                        datosIncidencia.HoraFin = data.GetString(data.GetOrdinal("HoraFin"));
                        datosIncidencia.HoraInicio = data.GetString(data.GetOrdinal("HoraInicio"));
                        datosIncidencia.DescripcionIncidencia = data.GetString(data.GetOrdinal("DescripcionIncidencia"));
                        datosIncidencia.AnalisisOrigen = data.GetString(data.GetOrdinal("AnalisisOrigen"));
                        datosIncidencia.Prioridad = data.GetInt32(data.GetOrdinal("Prioridad"));
                        datosIncidencia.TipoCategoria = data.GetString(data.GetOrdinal("TipoCategoria"));
                        datosIncidencia.IdMessageEmail = data.GetString(data.GetOrdinal("IdMessageEmail"));

                    }
                    await data.NextResultAsync();

                    if (data.HasRows)
                    {
                        while (await data.ReadAsync())
                        {
                            seguimientosIncidencia.Add(new DatosSeguimientoDTOs
                            {
                                IdSeguimiento = data.GetInt32(data.GetOrdinal("IdSeguimiento")),
                                IdIncidencia = data.GetInt32(data.GetOrdinal("IdIncidencia")),
                                FechaRegistro = data.GetDateTime(data.GetOrdinal("FechaRegistro")),
                                Descripcion = data.GetString(data.GetOrdinal("Descripcion"))
                            });
                        }
                    }

                    await data.NextResultAsync();

                    while (await data.ReadAsync())
                    {
                        persona.Persona = data.GetString(data.GetOrdinal("Persona"));
                        persona.Prioridad = data.GetString(data.GetOrdinal("Prioridad"));
                        persona.Estatus = data.GetString(data.GetOrdinal("Estatus"));
                        persona.Sucursal = data.GetString(data.GetOrdinal("Sucursal"));
                    }

                    /*await data.NextResultAsync();
                    if (data.HasRows)
                    {
                        while (await data.ReadAsync())
                        {
                            asignacionIncidenciaEnviada.IdAsignacionEnviada = data.GetInt32(data.GetOrdinal("IdAsignacionEnviada"));

                            asignacionIncidenciaEnviada.IdAsignacionIncidencia = data.GetInt32(data.GetOrdinal("IdAsignacionIncidencia"));
                            asignacionIncidenciaEnviada.IdAgente = data.GetString(data.GetOrdinal("IdAgente"));
                            asignacionIncidenciaEnviada.Email = data.GetString(data.GetOrdinal("Email"));
                            asignacionIncidenciaEnviada.NombreAgente = data.GetString(data.GetOrdinal("NombreAgente"));
                            asignacionIncidenciaEnviada.Puesto = data.GetString(data.GetOrdinal("Puesto"));
                            asignacionIncidenciaEnviada.IdTipoEnvio = data.GetInt32(data.GetOrdinal("IdTipoEnvio"));
                            asignacionIncidenciaEnviada.TipoEnvio = data.GetString(data.GetOrdinal("TipoEnvio"));


                        }
                    }*/
                   /* await data.NextResultAsync();
                    if (data.HasRows)
                    {
                        while (await data.ReadAsync())
                        {
                            configuraciones.IdConfiguracion = data.GetInt32(data.GetOrdinal("IdConfiguracion"));

                            configuraciones.NombreApp = data.GetString(data.GetOrdinal("NombreApp"));
                            configuraciones.Email = data.GetString(data.GetOrdinal("Email"));
                            configuraciones.Password = data.GetString(data.GetOrdinal("Password"));
                            configuraciones.Smtp = data.GetString(data.GetOrdinal("Smtp"));
                            configuraciones.Templae = data.GetString(data.GetOrdinal("Templae"));
                            /*configuraciones.FechaRegistro = data.GetDateTime(data.GetOrdinal("FechaRegistro"));
                            configuraciones.UsuarioRegistro = data.GetInt32(data.GetOrdinal("UsuarioRegistro"));
                            configuraciones.FechaEdicion = data.GetDateTime(data.GetOrdinal("FechaEdicion"));
                            configuraciones.UsuarioEdito = data.GetInt32(data.GetOrdinal("UsuarioEdito"));*/
                    /*    }
                    /*}*/
                    
                }


                //var configuraciones = await _context.Configuraciones.FirstOrDefaultAsync(p => p.NombreApp == "SEGUIMIENTO");

                /*  if (seguimientosIncidencia.Count > 0)
                  {*/
                string IdMessageOrigin = "";

                    string email_config = await ObtenerConfiguracionGeneral("EMAIL_CALLCENTER");

                    string password_config = await ObtenerConfiguracionGeneral("PASS_EMAIL_CALLCENTER");

                    string template_config = await ObtenerConfiguracionGeneral("NUEVO_SEGUIMIENTO_TEMPLATE");

                    string template_config_nueva = await ObtenerConfiguracionGeneral("NUEVA_INCIDENCIA_TEMPLATE");

                    string smtp_config = await ObtenerConfiguracionGeneral("SMTP_EMAIL_CALLCENTER");

                    int puerto_config = Convert.ToInt32(await ObtenerConfiguracionGeneral("PUERTO_EMAIL_CALLCENTER"));

                    if (email_config.Length <= 0 || password_config.Length <= 0 || template_config.Length <= 0)
                    {
                        throw new ExceptionError("Tuvimos un problema al cargar las configuraciones del correo ", null, HttpStatusCode.Found);
                    }
                    else
                    {
                        string key = _config["ConfigSecret:Key"];
                        email_config = _desencryptacionService.DesencryptarValor(email_config, key);
                        password_config = _desencryptacionService.DesencryptarValor(password_config, key);
                    }

                    var fecha = DateTime.UtcNow;
                    string fechaSeguimiento = "N/A";

                    if (seguimientosIncidencia.Count > 0)
                        fechaSeguimiento = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                                               .ToTitleCase(seguimientosIncidencia[0].FechaRegistro.ToString("dd 'de' MMMM, yyyy", new System.Globalization.CultureInfo("es-MX")));


                    
                    if (asignacionIncidenciaEnviada.Email != "")
                    {

                        string estado = "ENVIADO";
                        string errorMensaje = "";


                    


                    // NUEVA incidencia
                    string templateBaseNueva = template_config_nueva.Replace("FolioText", datosIncidencia.Folio);
                    templateBaseNueva = templateBaseNueva.Replace("CategoriaText", datosIncidencia.TipoCategoria);
                    templateBaseNueva = templateBaseNueva.Replace("PrioridadText", persona.Prioridad);
                    templateBaseNueva = templateBaseNueva.Replace("EstatusText", persona.Estatus);
                    templateBaseNueva = templateBaseNueva.Replace("SolicitanteText", persona.Persona);
                    templateBaseNueva = templateBaseNueva.Replace("SucursalText", persona.Sucursal);
                    templateBaseNueva = templateBaseNueva.Replace("ResponsableText", asignacionIncidenciaEnviada.NombreAgente);
                    templateBaseNueva = templateBaseNueva.Replace("FechaSeguimientoText", fechaSeguimiento);
                    templateBaseNueva = templateBaseNueva.Replace("DetalleText", datosIncidencia.DescripcionIncidencia);
                    templateBaseNueva = templateBaseNueva.Replace("FechaInicioText", datosIncidencia.FechaInicio + ' ' + datosIncidencia.HoraInicio);
                    templateBaseNueva = templateBaseNueva.Replace("FechaFinText", datosIncidencia.FechaFin + ' ' + datosIncidencia.HoraFin);
                    if (seguimientosIncidencia.Count > 0)
                        templateBaseNueva = templateBaseNueva.Replace("SeguimientoText", seguimientosIncidencia[0].Descripcion);
                    else
                        templateBaseNueva = templateBaseNueva.Replace("SeguimientoText", "N/A");


                    /* var emailNuevo = new MimeMessage();

                     emailNuevo.From.Add(MailboxAddress.Parse(email_config));

                     // Destinatario PRO
                     emailNuevo.To.Add(MailboxAddress.Parse("fgarcia@grupoconserva.mx"));
                     //Copia
                     //
                     if (valuesDTOs.IdTipoEnvio == 1)
                         emailNuevo.To.Add(MailboxAddress.Parse(valuesDTOs.Email));
                     else if (valuesDTOs.IdTipoEnvio == 2)
                         emailNuevo.Cc.Add(MailboxAddress.Parse(valuesDTOs.Email));


                     // Asunto
                     emailNuevo.Subject = "[Folio #" + datosIncidencia.Folio + "]";

                     string formato = datosIncidencia.IdMessageEmail.StartsWith("<") ? datosIncidencia.IdMessageEmail : $"<{datosIncidencia.IdMessageEmail}>";

                     emailNuevo.Headers.Remove(HeaderId.InReplyTo);
                     emailNuevo.Headers.Add(HeaderId.InReplyTo, formato);

                     // References debe contener el ID al que responde
                     emailNuevo.Headers.Remove(HeaderId.References);
                     emailNuevo.Headers.Add(HeaderId.References, formato);

                     emailNuevo.Body = new TextPart(TextFormat.Html)
                     {
                         Text = templateBaseNueva
                     };

                     // 2. Configurar el cliente SMTP de MailKit
                     using var smtpNueva = new MailKit.Net.Smtp.SmtpClient();

                     try
                     {
                         smtpNueva.ServerCertificateValidationCallback = (s, c, h, e) => true;

                         await smtpNueva.ConnectAsync(smtp_config, puerto_config, SecureSocketOptions.SslOnConnect);


                         await smtpNueva.AuthenticateAsync(email_config, password_config);

                         // Enviar el correo
                         await smtpNueva.SendAsync(emailNuevo);
                         Console.WriteLine("¡Correo enviado con éxito!");
                         result = true;
                     }
                     catch (Exception ex)
                     {
                         Console.WriteLine($"Error al enviar el correo: {ex.Message}");
                     }
                     finally
                     {
                         // Desconectarse limpiamente del servidor
                         await smtpNueva.DisconnectAsync(true);
                     }
                    */

                    string cadenaSeguimientos = "";
                    if (seguimientosIncidencia.Count > 0)
                    {
                        var email = new MimeMessage();

                        email.From.Add(MailboxAddress.Parse(email_config));

                        foreach( var seguimiento in seguimientosIncidencia)
                        {
                            //Seguimiento ultimo
                            string templateBase = template_config.Replace("FolioText", datosIncidencia.Folio);
                            templateBase = templateBase.Replace("CategoriaText", datosIncidencia.TipoCategoria);
                            templateBase = templateBase.Replace("PrioridadText", persona.Prioridad);
                            templateBase = templateBase.Replace("EstatusText", persona.Estatus);
                            templateBase = templateBase.Replace("SolicitanteText", persona.Persona);
                            templateBase = templateBase.Replace("SucursalText", persona.Sucursal);
                            templateBase = templateBase.Replace("ResponsableText", asignacionIncidenciaEnviada.NombreAgente);
                            templateBase = templateBase.Replace("FechaSeguimientoText", fechaSeguimiento);
                            templateBase = templateBase.Replace("DetalleText", datosIncidencia.DescripcionIncidencia);
                            templateBase = templateBase.Replace("FechaInicioText", datosIncidencia.FechaInicio + ' ' + datosIncidencia.HoraInicio);
                            templateBase = templateBase.Replace("FechaFinText", datosIncidencia.FechaFin + ' ' + datosIncidencia.HoraFin);
                            if (seguimientosIncidencia.Count > 0)
                                templateBase = templateBase.Replace("SeguimientoText", seguimiento.Descripcion);
                            else
                                templateBase = templateBase.Replace("SeguimientoText", "N/A");

                            cadenaSeguimientos += templateBase + "<br>";
                        }



                        // Destinatario PRO
                        //  email.To.Add(MailboxAddress.Parse("fgarcia@grupoconserva.mx"));
                        //Copiax 
                        //valuesDTOs.Email = "fgarcia@grupoconserva.mx";
                        if (valuesDTOs.IdTipoEnvio == 1)
                            email.To.Add(MailboxAddress.Parse(valuesDTOs.Email));
                        else if (valuesDTOs.IdTipoEnvio == 2)
                            email.Cc.Add(MailboxAddress.Parse(valuesDTOs.Email));



                        // Asunto
                        email.Subject = "[Folio #" + datosIncidencia.Folio + "]";

                        // Si en la BD lo guardaste solo como el texto, le agregamos los <>
                       string formatoId = datosIncidencia.IdMessageEmail.StartsWith("<") ? datosIncidencia.IdMessageEmail : $"<{datosIncidencia.IdMessageEmail}>";

                      /*  email.Headers.Remove(HeaderId.InReplyTo); 
                        email.Headers.Add(HeaderId.InReplyTo, formatoId);

                        // References debe contener el ID al que responde
                        email.Headers.Remove(HeaderId.References);
                        email.Headers.Add(HeaderId.References, formatoId);*/

                        string finalTemplate = cadenaSeguimientos + @"" + templateBaseNueva;

                        email.Body = new TextPart(TextFormat.Html)
                        {
                            Text = finalTemplate//cadenaSeguimientos + "<br>" + templateBaseNueva
                        };

                        // 2. Configurar el cliente SMTP de MailKit
                        using var smtp = new MailKit.Net.Smtp.SmtpClient();

                        try
                        {
                            smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                            string idUnico = Guid.NewGuid().ToString();
                            email.MessageId = $"{idUnico}@conserva.com.mx";

                   




                            await smtp.ConnectAsync(smtp_config, puerto_config, SecureSocketOptions.SslOnConnect);


                            await smtp.AuthenticateAsync(email_config, password_config);

                            // Enviar el correo
                            await smtp.SendAsync(email);


                            IdMessageOrigin = email.MessageId;
                            Console.WriteLine("¡Correo enviado con éxito!");
                            result = true;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al enviar el correo: {ex.Message}");
                        }
                        finally
                        {
                            // Desconectarse limpiamente del servidor
                            await smtp.DisconnectAsync(true);
                        }

                    
                    }
                    else
                    {
                        var emailNuevo = new MimeMessage();

                        emailNuevo.From.Add(MailboxAddress.Parse(email_config));

                        // Destinatario PRO
                        //emailNuevo.To.Add(MailboxAddress.Parse("garcia.toledo.fabian@gmail.com"));
                        //Copia
                        //
                        if (valuesDTOs.IdTipoEnvio == 1)
                            emailNuevo.To.Add(MailboxAddress.Parse(valuesDTOs.Email));
                        else if (valuesDTOs.IdTipoEnvio == 2)
                            emailNuevo.Cc.Add(MailboxAddress.Parse(valuesDTOs.Email));


                        // Asunto
                        emailNuevo.Subject = "[Folio #" + datosIncidencia.Folio + "]";

                        string formato = datosIncidencia.IdMessageEmail.StartsWith("<") ? datosIncidencia.IdMessageEmail : $"<{datosIncidencia.IdMessageEmail}>";

                        emailNuevo.Headers.Remove(HeaderId.InReplyTo);
                        emailNuevo.Headers.Add(HeaderId.InReplyTo, formato);

                        // References debe contener el ID al que responde
                        emailNuevo.Headers.Remove(HeaderId.References);
                        emailNuevo.Headers.Add(HeaderId.References, formato);

                        emailNuevo.Body = new TextPart(TextFormat.Html)
                        {
                            Text = templateBaseNueva
                        };

                        // 2. Configurar el cliente SMTP de MailKit
                        using var smtpNueva = new MailKit.Net.Smtp.SmtpClient();

                        try
                        {
                            smtpNueva.ServerCertificateValidationCallback = (s, c, h, e) => true;

                            await smtpNueva.ConnectAsync(smtp_config, puerto_config, SecureSocketOptions.SslOnConnect);


                            await smtpNueva.AuthenticateAsync(email_config, password_config);

                            // Enviar el correo
                            await smtpNueva.SendAsync(emailNuevo);
                            Console.WriteLine("¡Correo enviado con éxito!");
                            result = true;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al enviar el correo: {ex.Message}");
                        }
                        finally
                        {
                            // Desconectarse limpiamente del servidor
                            await smtpNueva.DisconnectAsync(true);
                        }
                   
                    }

                    var paramCorreoId = new List<SqlParameter>
                                 {
                                    new SqlParameter("@IdIncidencia",  datosIncidencia.IdIncidencia),
                                    new SqlParameter("@IdMessageEmail",  IdMessageOrigin),
                                };


                    await using var idemail = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspEditIncidenciaIdMessageEmail", paramCorreoId);

                    
                    /* if(valuesDTOs.IdResponsable == "")
                     {
                         var paramCorreo = new List<SqlParameter>
                                  {
                                     new SqlParameter("@IdIncidencia", datosIncidencia.IdIncidencia),
                                      new SqlParameter("@IdAgente", valuesDTOs.IdAgente),
                                      new SqlParameter("@IdTipoEnvio", valuesDTOs.IdTipoEnvio),
                                      new SqlParameter("@Sucursal", valuesDTOs.Sucursal),
                                      new SqlParameter("@Puesto", valuesDTOs.Puesto),
                                      new SqlParameter("@Email", valuesDTOs.Email),
                                      new SqlParameter("@UserId", userId)

                                 };

                         await using var enviado = await _uw.procedures.ExecuteStoredProcedureReaderAsync("uspInsertAsignacionIncidenciaEnviada", paramCorreo);

                     }*/




                }
               /* }
                else
                {
                    throw new ExceptionError("No se han agregado seguimientos no se envio ningun email.!!", null, HttpStatusCode.Found);
                }*/

                    return result;

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }
        }

        public async Task<List<IncidenciaResumenOperativo>> GetResumenOperativo(FiltrosDashboardDTOs valuesDTOs,int UserId)
        {
            try
            {
          
                var param = new[]
                {
                       new SqlParameter("@UserId", UserId),
                        new SqlParameter("@FechaInicio", valuesDTOs.FechaInicio ?? (object)DBNull.Value),
                     new SqlParameter("@FechaFin", valuesDTOs.FechaFin ?? (object)DBNull.Value),

                };

                var incidencias_resumen = await _uw.IncidenciaResumenOperativo.ExecuteStoredProcedureAsync("EXEC uspGetIncidenciasResumenOperativo @UserId", param);

                return incidencias_resumen;
            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las incidencias: " + ex.Message, null, HttpStatusCode.Found);

            }

        }


        public async Task<string> ObtenerConfiguracionGeneral(string codigo)
        {
            string valor = "";

            valor = await _context.ConfiguracionesGenerales
                                              .Where(p => p.Codigo == codigo)
                                              .Select(x => x.Valor)
                                              .FirstOrDefaultAsync();

            return valor;
        }

 

    }

  
}

