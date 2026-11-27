using CallCenter.DAL.Context;
using CallCenter.DAL.Entities;
using CallCenter.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CallCenter.ToolsEF.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            procedures = new ProceduresRepository(_context);
        }


        public IGenericRepository<Menu> _Menu;
        public IGenericRepository<Menu> Menu
        {
            get
            {
                return _Menu == null ? _Menu = new GenericRepository<Menu>(_context) : _Menu;
            }
        }

        public IGenericRepository<Roles> _Roles;
        public IGenericRepository<Roles> Roles
        {
            get
            {
                return _Roles == null ? _Roles = new GenericRepository<Roles>(_context) : _Roles;
            }
        }
        public IGenericRepository<Usuario> _Usuario;
        public IGenericRepository<Usuario> Usuario
        {
            get
            {
                return _Usuario == null ? _Usuario = new GenericRepository<Usuario>(_context) : _Usuario;
            }
        }
        public IGenericRepository<Usuarios> _Usuarios;
        public IGenericRepository<Usuarios> Usuarios
        {
            get
            {
                return _Usuarios == null ? _Usuarios = new GenericRepository<Usuarios>(_context) : _Usuarios;
            }
        }


        public IGenericRepository<UsuarioRol> _UsuarioRol;
        public IGenericRepository<UsuarioRol> UsuarioRol
        {
            get
            {
                return _UsuarioRol == null ? _UsuarioRol = new GenericRepository<UsuarioRol>(_context) : _UsuarioRol;
            }
        }

        public IGenericRepository<MenusUsuario> _MenusUsuario;
        public IGenericRepository<MenusUsuario> MenusUsuario
        {
            get
            {
                return _MenusUsuario == null ? _MenusUsuario = new GenericRepository<MenusUsuario>(_context) : _MenusUsuario;
            }
        }

        public IGenericRepository<Prioridad> _Prioridad;
        public IGenericRepository<Prioridad> Prioridad
        {
            get
            {
                return _Prioridad == null ? _Prioridad = new GenericRepository<Prioridad>(_context) : _Prioridad;
            }
        }

        public IGenericRepository<Estatus> _Estatus;
        public IGenericRepository<Estatus> Estatus
        {
            get
            {
                return _Estatus == null ? _Estatus = new GenericRepository<Estatus>(_context) : _Estatus;
            }
        }

        public IGenericRepository<Incidencia> _Incidencia;
        public IGenericRepository<Incidencia> Incidencia
        {
            get
            {
                return _Incidencia == null ? _Incidencia = new GenericRepository<Incidencia>(_context) : _Incidencia;
            }
        }

        public IGenericRepository<Categorias> _Categorias;
        public IGenericRepository<Categorias> Categorias
        {
            get
            {
                return _Categorias == null ? _Categorias = new GenericRepository<Categorias>(_context) : _Categorias;
            }
        }

        public IGenericRepository<Agentes> _Agentes;
        public IGenericRepository<Agentes> Agentes
        {
            get
            {
                return _Agentes == null ? _Agentes = new GenericRepository<Agentes>(_context) : _Agentes;
            }
        }

        public IGenericRepository<TipoSeguimiento> _TipoSeguimiento;
        public IGenericRepository<TipoSeguimiento> TipoSeguimiento
        {
            get
            {
                return _TipoSeguimiento == null ? _TipoSeguimiento = new GenericRepository<TipoSeguimiento>(_context) : _TipoSeguimiento;
            }
        }

        public IGenericRepository<AgenteResponsable> _AgenteResponsable;
        public IGenericRepository<AgenteResponsable> AgenteResponsable
        {
            get
            {
                return _AgenteResponsable == null ? _AgenteResponsable = new GenericRepository<AgenteResponsable>(_context) : _AgenteResponsable;
            }
        }


        public IGenericRepository<GraficaIncidencia> _GraficaIncidencia;
        public IGenericRepository<GraficaIncidencia> GraficaIncidencia
        {
            get
            {
                return _GraficaIncidencia == null ? _GraficaIncidencia = new GenericRepository<GraficaIncidencia>(_context) : _GraficaIncidencia;
            }
        }

        public IGenericRepository<Seguimiento> _Seguimiento;
        public IGenericRepository<Seguimiento> Seguimiento
        {
            get
            {
                return _Seguimiento == null ? _Seguimiento = new GenericRepository<Seguimiento>(_context) : _Seguimiento;
            }
        }

        public IGenericRepository<Persona> _Persona;
        public IGenericRepository<Persona> Persona
        {
            get
            {
                return _Persona == null ? _Persona = new GenericRepository<Persona>(_context) : _Persona;
            }
        }
        public IGenericRepository<Catalogos> _Catalogos;
        public IGenericRepository<Catalogos> Catalogos
        {
            get
            {
                return _Catalogos == null ? _Catalogos = new GenericRepository<Catalogos>(_context) : _Catalogos;
            }
        }
        public IGenericRepository<Responsable> _Responsable;
        public IGenericRepository<Responsable> Responsable
        {
            get
            {
                return _Responsable == null ? _Responsable = new GenericRepository<Responsable>(_context) : _Responsable;
            }
        }

        public IGenericRepository<Oficinas> _Oficinas;
        public IGenericRepository<Oficinas> Oficinas
        {
            get
            {
                return _Oficinas == null ? _Oficinas = new GenericRepository<Oficinas>(_context) : _Oficinas;
            }
        }

        public IGenericRepository<Clientes> _Clientes;
        public IGenericRepository<Clientes> Clientes
        {
            get
            {
                return _Clientes == null ? _Clientes = new GenericRepository<Clientes>(_context) : _Clientes;
            }
        }
        public IGenericRepository<FechaHora> _FechaHora;
        public IGenericRepository<FechaHora> FechaHora
        {
            get
            {
                return _FechaHora == null ? _FechaHora = new GenericRepository<FechaHora>(_context) : _FechaHora;
            }
        }

        public IGenericRepository<Estados> _Estados;
        public IGenericRepository<Estados> Estados
        {
            get
            {
                return _Estados == null ? _Estados = new GenericRepository<Estados>(_context) : _Estados;
            }
        }

        public IGenericRepository<Municipios> _Municipios;
        public IGenericRepository<Municipios> Municipios
        {
            get
            {
                return _Municipios == null ? _Municipios = new GenericRepository<Municipios>(_context) : _Municipios;
            }
        }
        public IGenericRepository<Localidades> _Localidades;
        public IGenericRepository<Localidades> Localidades
        {
            get
            {
                return _Localidades == null ? _Localidades = new GenericRepository<Localidades>(_context) : _Localidades;
            }
        }

        public IGenericRepository<AsignacionIncidencia> _AsignacionIncidencia;
        public IGenericRepository<AsignacionIncidencia> AsignacionIncidencia
        {
            get
            {
                return _AsignacionIncidencia == null ? _AsignacionIncidencia = new GenericRepository<AsignacionIncidencia>(_context) : _AsignacionIncidencia;
            }
        }

        public IGenericRepository<AsignacionIncidenciaEnviada> _AsignacionIncidenciaEnviada;
        public IGenericRepository<AsignacionIncidenciaEnviada> AsignacionIncidenciaEnviada
        {
            get
            {
                return _AsignacionIncidenciaEnviada == null ? _AsignacionIncidenciaEnviada = new GenericRepository<AsignacionIncidenciaEnviada>(_context) : _AsignacionIncidenciaEnviada;
            }
        }

        public IGenericRepository<CorreosAsignacion> _CorreosAsignacion;
        public IGenericRepository<CorreosAsignacion> CorreosAsignacion
        {
            get
            {
                return _CorreosAsignacion == null ? _CorreosAsignacion = new GenericRepository<CorreosAsignacion>(_context) : _CorreosAsignacion;
            }
        }

        public IGenericRepository<ReportePrioridadEstatus> _ReportePrioridadEstatus;
        public IGenericRepository<ReportePrioridadEstatus> ReportePrioridadEstatus
        {
            get
            {
                return _ReportePrioridadEstatus == null ? _ReportePrioridadEstatus = new GenericRepository<ReportePrioridadEstatus>(_context) : _ReportePrioridadEstatus;
            }
        }
        public IGenericRepository<PerfilUsuario> _PerfilUsuario;
        public IGenericRepository<PerfilUsuario> PerfilUsuario
        {
            get
            {
                return _PerfilUsuario == null ? _PerfilUsuario = new GenericRepository<PerfilUsuario>(_context) : _PerfilUsuario;
            }
        }

        public IGenericRepository<CataTipoEnvioEmail> _CataTipoEnvioEmail;
        public IGenericRepository<CataTipoEnvioEmail> CataTipoEnvioEmail
        {
            get
            {
                return _CataTipoEnvioEmail == null ? _CataTipoEnvioEmail = new GenericRepository<CataTipoEnvioEmail>(_context) : _CataTipoEnvioEmail;
            }
        }

        public IGenericRepository<MotivoLlamada> _MotivoLlamada;
        public IGenericRepository<MotivoLlamada> MotivoLlamada
        {
            get
            {
                return _MotivoLlamada == null ? _MotivoLlamada = new GenericRepository<MotivoLlamada>(_context) : _MotivoLlamada;
            }
        }

        public IGenericRepository<CasoCategoria> _CasoCategoria;
        public IGenericRepository<CasoCategoria> CasoCategoria
        {
            get
            {
                return _CasoCategoria == null ? _CasoCategoria = new GenericRepository<CasoCategoria>(_context) : _CasoCategoria;
            }
        }

        public IGenericRepository<TipoHomologacionCategoria> _TipoHomologacionCategoria;
        public IGenericRepository<TipoHomologacionCategoria> TipoHomologacionCategoria
        {
            get
            {
                return _TipoHomologacionCategoria == null ? _TipoHomologacionCategoria = new GenericRepository<TipoHomologacionCategoria>(_context) : _TipoHomologacionCategoria;
            }
        }

        public IGenericRepository<HomologacionCategoria>_HomologacionCategoria;
        public IGenericRepository<HomologacionCategoria> HomologacionCategoria
        {
            get
            {
                return _HomologacionCategoria == null ? _HomologacionCategoria = new GenericRepository<HomologacionCategoria>(_context) : _HomologacionCategoria;
            }
        }

        public IGenericRepository<TipoMotivoAtraso> _TipoMotivoAtraso;
        public IGenericRepository<TipoMotivoAtraso> TipoMotivoAtraso
        {
            get
            {
                return _TipoMotivoAtraso == null ? _TipoMotivoAtraso = new GenericRepository<TipoMotivoAtraso>(_context) : _TipoMotivoAtraso;
            }
        }

        public IGenericRepository<SucursalZona> _SucursalZona;
        public IGenericRepository<SucursalZona> SucursalZona
        {
            get
            {
                return _SucursalZona == null ? _SucursalZona = new GenericRepository<SucursalZona>(_context) : _SucursalZona;
            }
        }

        public IGenericRepository<ConfiguracionesGenerales> _ConfiguracionesGenerales;
        public IGenericRepository<ConfiguracionesGenerales> ConfiguracionesGenerales
        {
            get
            {
                return _ConfiguracionesGenerales == null ? _ConfiguracionesGenerales = new GenericRepository<ConfiguracionesGenerales>(_context) : _ConfiguracionesGenerales;
            }
        }

        public IGenericRepository<IncidenciaAlerta> _IncidenciaAlerta;
        public IGenericRepository<IncidenciaAlerta> IncidenciaAlerta
        {
            get
            {
                return _IncidenciaAlerta == null ? _IncidenciaAlerta = new GenericRepository<IncidenciaAlerta>(_context) : _IncidenciaAlerta;
            }
        }

        public IGenericRepository<IncidenciaResumenOperativo> _IncidenciaResumenOperativo;
        public IGenericRepository<IncidenciaResumenOperativo> IncidenciaResumenOperativo
        {
            get
            {
                return _IncidenciaResumenOperativo == null ? _IncidenciaResumenOperativo = new GenericRepository<IncidenciaResumenOperativo>(_context) : _IncidenciaResumenOperativo;
            }
        }

        public IProceduresRepository procedures { get; }


        public void Dispose()
        {
            _context.Dispose();
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        public async Task ReiniciarConexionAsync()
        {
            var conexion = _context.Database.GetDbConnection();

            // 1. Si está abierta (bloqueada por el primer reader), la cerramos para limpiar
            if (conexion.State == System.Data.ConnectionState.Open)
            {
                await conexion.CloseAsync();
            }

            await conexion.OpenAsync();
        }
    }
}
