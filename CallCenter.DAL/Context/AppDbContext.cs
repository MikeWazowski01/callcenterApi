using CallCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


namespace CallCenter.DAL.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Menu> Menu { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<UsuarioRol> UsuarioRol { get; set; }
        public DbSet<MenusUsuario> MenusUsuario { get; set; }
        public DbSet<Prioridad> Prioridad { get; set; }
        public DbSet<Estatus> Estatus { get; set; }
        public DbSet<Incidencia> Incidencia { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Seguimiento> Seguimiento { get; set; }
        public DbSet<Persona> Persona { get; set; }
        public DbSet<GraficaIncidencia> GraficaIncidencia { get; set; }
        public DbSet<Catalogos> Catalogos { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Responsable> Responsable { get; set; }
        public DbSet<AgenteResponsable> AgenteResponsable { get; set; }
        public DbSet<Oficinas> Oficinas { get; set; }
        public DbSet<Clientes> Cliente { get; set; }
        public DbSet<FechaHora> FechaHora { get; set; }
        public DbSet<Estados> Estados { get; set; }
        public DbSet<Municipios> Municipios { get; set; }
        public DbSet<Localidades> Localidades { get; set; }
        public DbSet<TipoSeguimiento> TipoSeguimiento { get; set; }
        public DbSet<AsignacionIncidencia> AsignacionIncidencia { get; set; }
        public DbSet<AsignacionIncidenciaEnviada> AsignacionIncidenciaEnviada { get; set; }
        public DbSet<CorreosAsignacion> CorreosAsignacion { get; set; }
        public DbSet<ConfiguracionesGenerales> ConfiguracionesGenerales { get; set; }
        public DbSet<ReportePrioridadEstatus> ReportePrioridadEstatus { get; set; }
        public DbSet<PerfilUsuario> PerfilUsuario { get;set; }
        public DbSet<CataTipoEnvioEmail> CataTipoEnvioEmail { get; set; }
        public DbSet<MotivoLlamada> MotivoLlamada { get; set; }
        public DbSet<CasoCategoria> CasoCategoria { get; set; }
        public DbSet<TipoHomologacionCategoria> TipoHomologacionCategoria { get; set; }
        public DbSet<HomologacionCategoria> HomologacionCategoria { get; set; }
        public DbSet<TipoMotivoAtraso> TipoMotivoAtraso { get; set; }
        public DbSet<SucursalZona> SucursalZona { get; set; }
        public DbSet<IncidenciaResumenOperativo> IncidenciaResumenOperativo { get; set; }

        public DbSet<IncidenciaAlerta> IncidenciaAlerta { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IncidenciaResumenOperativo>().HasNoKey();
            modelBuilder.Entity<MenusUsuario>().HasNoKey();
            modelBuilder.Entity<GraficaIncidencia>().HasNoKey();
            modelBuilder.Entity<Catalogos>().HasNoKey();
            modelBuilder.Entity<ReportePrioridadEstatus>().HasNoKey();
            modelBuilder.Entity<PerfilUsuario>().HasNoKey();
            modelBuilder.Entity<HomologacionCategoria>().HasNoKey();
            modelBuilder.Entity<AsignacionIncidenciaEnviada>()
    .Property(t => t.FechaEnvio)
    .HasColumnType("datetime");
            modelBuilder.Entity<FechaHora>().HasNoKey();
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
