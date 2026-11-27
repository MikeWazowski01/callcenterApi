using CallCenter.BLL.Interfaces;
using CallCenter.BLL.Services;
using CallCenter.DAL.Repositories;
using CallCenter.DAL.Repositories.Implementations;
using CallCenter.DAL.Repositories.Interfaces;
using CallCenter.ToolsEF.UnitOfWork;
using Polly;
using Polly.Extensions.Http;

namespace CallCenter.Api.Configuration
{
    internal static class Dependencies
    {
        internal static void MyDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddTransient<IMenuService, MenuService>();
            services.AddTransient<ILoginService, LoginService>();
            services.AddTransient<IAdministradorService, AdministradorService>();
            services.AddTransient<IEstatusService, EstatusService>();
            services.AddTransient<IPrioridadService, PrioridadService>();
            services.AddTransient<IIncidenciaService, IncidenciaService>();
            services.AddTransient<ICategoriaService, CategoriaService>();
            services.AddTransient<IAgentesService, AgentesService>();
            services.AddTransient<ISeguimientoService, SeguimientoService>();
            services.AddTransient<IPersonaService, PersonaService>();
            services.AddTransient<ICatalagosService, CatalogosService>();
            services.AddTransient<IUsuariosService, UsuariosService>();
            services.AddTransient<IResponsableService, ResponsableService>();
            services.AddTransient<IOficinasService, OficinaService>();
            services.AddTransient<IClientesService, ClientesService>();
            services.AddTransient<IRolesService, RolesService>();
            services.AddTransient<IReportesService, ReportesService>();
            services.AddTransient<IConfiguracionService, ConfiguracionService>();
            services.AddTransient<IAlertasService, AlertaService>();
            services.AddTransient<IEmailService, EmailService>();

            static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
            {
                return HttpPolicyExtensions
                    .HandleTransientHttpError()
                    .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
                    .WaitAndRetryAsync(6, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
            }
        }
    }
}
