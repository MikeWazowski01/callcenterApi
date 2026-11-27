using CallCenter.DAL.Entities;
using CallCenter.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.ToolsEF.UnitOfWork
{
    public interface IUnitOfWork: IDisposable
    {
        public IGenericRepository<Menu> Menu { get; }
        public IGenericRepository<Roles> Roles { get; }
        public IGenericRepository<Usuario> Usuario { get; }
        public IGenericRepository<UsuarioRol> UsuarioRol { get; }
        public IGenericRepository<MenusUsuario> MenusUsuario { get; }
        public IGenericRepository<Prioridad> Prioridad { get; }
        public IGenericRepository<Estatus> Estatus { get; }
        public IGenericRepository<Incidencia> Incidencia { get; }
        public IGenericRepository<Categorias> Categorias { get; }
        public IGenericRepository<Agentes> Agentes { get; }
        public IGenericRepository<AgenteResponsable> AgenteResponsable { get; }
        public IGenericRepository<Seguimiento> Seguimiento { get; }
        public IGenericRepository<Persona> Persona { get; }
        public IGenericRepository<GraficaIncidencia> GraficaIncidencia { get; }
        public IGenericRepository<Catalogos> Catalogos { get; }
        public IGenericRepository<Usuarios> Usuarios { get; }
        public IGenericRepository<Responsable> Responsable { get; }
        public IGenericRepository<Oficinas> Oficinas { get; }
        public IGenericRepository<Clientes> Clientes { get; }
        public IGenericRepository<FechaHora> FechaHora { get; }
        public IGenericRepository<Estados> Estados { get; }
        public IGenericRepository<Municipios> Municipios { get; }
        public IGenericRepository<Localidades> Localidades { get; }
        public IGenericRepository<TipoSeguimiento> TipoSeguimiento { get; }
        public IGenericRepository<AsignacionIncidencia> AsignacionIncidencia { get; }
        public IGenericRepository<AsignacionIncidenciaEnviada> AsignacionIncidenciaEnviada { get; }
        public IGenericRepository<CorreosAsignacion> CorreosAsignacion { get; }
        public IGenericRepository<ReportePrioridadEstatus> ReportePrioridadEstatus { get; }
        public IGenericRepository<PerfilUsuario> PerfilUsuario { get; }
        public IGenericRepository<CataTipoEnvioEmail> CataTipoEnvioEmail { get; }
        public IGenericRepository<MotivoLlamada> MotivoLlamada { get; }
        public IGenericRepository<CasoCategoria> CasoCategoria { get; }
        public IGenericRepository<TipoHomologacionCategoria> TipoHomologacionCategoria { get; }
        public IGenericRepository<HomologacionCategoria> HomologacionCategoria { get; }
        public IGenericRepository<TipoMotivoAtraso> TipoMotivoAtraso { get; }
        public IGenericRepository<SucursalZona> SucursalZona { get; }
        public IGenericRepository<ConfiguracionesGenerales> ConfiguracionesGenerales { get; }

        public IGenericRepository<IncidenciaAlerta> IncidenciaAlerta { get; }
        public IGenericRepository<IncidenciaResumenOperativo> IncidenciaResumenOperativo { get; }
        public IProceduresRepository procedures { get; }
        public int Save();
        Task ReiniciarConexionAsync();
    }
}
