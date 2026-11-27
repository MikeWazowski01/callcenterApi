using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.DAL.Context;
using CallCenter.DAL.Entities;
using CallCenter.ToolsEF.UnitOfWork;
using Encryptacion.Interface;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class EmailService: IEmailService
    {
        private readonly IConfiguration _config;
        private readonly IUnitOfWork _uw;
        private readonly AppDbContext _context;
        private readonly IDesencryptacionService _desencryptacionService;
        public EmailService(IUnitOfWork uw, IDesencryptacionService desencryptacionService, IConfiguration config, AppDbContext context)
        {
            _uw = uw;
            _context = context;
            _desencryptacionService = desencryptacionService;
            _config = config;
        }

        public async Task<string> EnviarAlertaVencimiento(IncidenciaAlertaDTOs incidencias)
        {
            //Registramos los Agentes Asignados
            string email_config = await ObtenerConfiguracionGeneral("EMAIL_CALLCENTER");

            string password_config = await ObtenerConfiguracionGeneral("PASS_EMAIL_CALLCENTER");

            string template_config = await ObtenerConfiguracionGeneral("ALERTAS_VENCIMIENTO");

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
            string[] agentes  = string.IsNullOrWhiteSpace(incidencias.EmailAgentes)
            ? new string[0] 
              : incidencias.EmailAgentes.Split(',').Select(c => c.Trim()).ToArray();



            string templateBase = template_config.Replace("FolioText", incidencias.Folio);
            templateBase = templateBase.Replace("ResponsableText", incidencias.NombreResponsable);
            templateBase = templateBase.Replace("MensajeText", incidencias.Mensaje);          
            templateBase = templateBase.Replace("DetalleText", incidencias.IncidenciaDetalle);
            templateBase = templateBase.Replace("FechaFinText", incidencias.FechaFin);

            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(email_config));

  
            email.To.Add(MailboxAddress.Parse("callcenter@grupoconserva.mx"));
            email.To.Add(MailboxAddress.Parse(incidencias.EmailResponsable)); //incidencias.EmailResponsable));

            foreach (var agente in agentes)
            {
                string[] correos = agente.Split("-");
                string correo = correos[0];
             //   correo = "fgarcia@grupoconserva.mx";
                if (Convert.ToInt32(correos[1]) == 1)
                    email.To.Add(MailboxAddress.Parse(correo));
                else if (Convert.ToInt32(correos[1]) == 2)
                    email.Cc.Add(MailboxAddress.Parse(correo));

            }

            // Asunto
            email.Subject = "[Folio #" + incidencias.Folio + "]";   //
            // Cuerpo del mensaje (Puede ser texto plano o HTML)
     
            string formatoId = incidencias.IdMessageEmail.StartsWith("<") ? incidencias.IdMessageEmail : $"<{incidencias.IdMessageEmail}>";

            email.Headers.Remove(HeaderId.InReplyTo);
            email.Headers.Add(HeaderId.InReplyTo, formatoId);

            // References debe contener el ID al que responde
            email.Headers.Remove(HeaderId.References);
            email.Headers.Add(HeaderId.References, formatoId);

            email.Body = new TextPart(TextFormat.Html)
            {
                Text = templateBase
            };

            // 2. Configurar el cliente SMTP de MailKit
            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            try
            {
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;


                await smtp.ConnectAsync(smtp_config, puerto_config, SecureSocketOptions.SslOnConnect);

                await smtp.AuthenticateAsync(email_config, password_config);

                // Enviar el correo
                await smtp.SendAsync(email);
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

            return "Alerta enviada Exitosamente!!";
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
