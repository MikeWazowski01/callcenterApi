using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class CatalogosService:ICatalagosService
    {
        private readonly IUnitOfWork _uw;

        public CatalogosService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<CatalagosSIAFIDDTO>> GetPais()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "PAIS");
                var catalagos = await _uw.Catalogos.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return catalagos.Select(catalogo => new CatalagosSIAFIDDTO
                {
                    TAPAICOD = catalogo.TAPAICOD,
                    TAPAINOM = catalogo.TAPAINOM

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de pais." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<CatalagosMunicipioSIAFIDDTO>> GetMunicipios(string TADEPCOD)
        {
            try
            {
           
                var param = new[]
                {
                     new SqlParameter("@Opcion", "MUNICIPIOS"),
                     new SqlParameter("@Parametro", TADEPCOD)

                };

                var municipios = await _uw.Municipios.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion,@Parametro", param);

                return municipios.Select(municipio => new CatalagosMunicipioSIAFIDDTO
                {
                    TAMUNCOD = municipio.TAMUNCOD,
                    TAMUNNOM = municipio.TAMUNNOM

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de pais." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<CatalagosLocalidadSIAFIDDTO>> GetLocalidades(string TAMUNCOD,string TADEPCOD)
        {
            try
            {

                var param = new[]
                {
                     new SqlParameter("@Opcion", "LOCALIDADES"),
                     new SqlParameter("@Parametro1", TADEPCOD),
                     new SqlParameter("@Parametro2", TAMUNCOD)

                };

                var localidades = await _uw.Localidades.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion,@Parametro1,@Parametro2", param);

                return localidades.Select(localidad => new CatalagosLocalidadSIAFIDDTO
                {
                    TABARCOD = localidad.TABARCOD,
                    TABARNOM = localidad.TABARNOM

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de pais." + ex.Message, null, HttpStatusCode.Found);
            }
        }
        public async Task<List<CatalagosEstadoSIAFIDDTO>> GetEstados()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "ESTADOS");

                var estados = await _uw.Estados.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return estados.Select(estado => new CatalagosEstadoSIAFIDDTO
                {
                    TADEPCOD = estado.TADEPCOD,
                    TADEPNOM = estado.TADEPNOM

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de los Estados:" + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<TipoMotivoAtrasoDTOs>> GetTipoMotivoAtraso()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "TIPOMOTIVOATRASO");

                var tipo = await _uw.TipoMotivoAtraso.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return tipo.Select(tipos => new TipoMotivoAtrasoDTOs
                {
                    IdTipoMotivoAtraso = tipos.IdTipoMotivoAtraso,
                    Codigo = tipos.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de los Tipos Motivos Atraso:" + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<FechaHoraDTOs>> GetFechaHora()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "FECHAHORA");
                var fechasHora = await _uw.FechaHora.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return fechasHora.Select(fechaHora => new FechaHoraDTOs
                {
                    fechaInicio = fechaHora.fechaInicio,
                    horaInicio = fechaHora.horaInicio,
                    fechaFin = fechaHora.fechaFin,
                    horaFin = fechaHora.horaFin,
                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de la Fecha y Hora:" + ex.Message, null, HttpStatusCode.Found);
            }
        }
        public async Task<List<CataAgenteResponsableDTOs>> GetCataResponsables()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "RESPONSABLES");
                var responsable = await _uw.AgenteResponsable.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return responsable.Select(responsable => new CataAgenteResponsableDTOs
                {
                    IdResponsable = responsable.IdResponsable,
                    NombreResponsable = responsable.NombreResponsable,
                    Email = responsable.Email

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de pais." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<CataTipoSeguimientoDTOs>> GetTipoSeguimiento()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "TIPOSEGUIMIENTO");
                var tiposeguimiento = await _uw.TipoSeguimiento.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return tiposeguimiento.Select(tiposeguimiento => new CataTipoSeguimientoDTOs
                {
                    IdTipoSeguimiento = tiposeguimiento.IdTipoSeguimiento,
                    Descripcion = tiposeguimiento.Descripcion

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de pais." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<MotivoLlamadaDTOs>> GetMotivoLlamada()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "MOTIVOLLAMDA");
                var motivollamada = await _uw.MotivoLlamada.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return motivollamada.Select(motivollamada => new MotivoLlamadaDTOs
                {
                    IdLlamadaCategoria = motivollamada.IdLlamadaCategoria,
                    Codigo = motivollamada.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de llamadas." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<CasoCategoriaDTOs>> GetCasoCategoria()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "CASOCATEGORIA");
                var casocategoria = await _uw.CasoCategoria.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return casocategoria.Select(caso => new CasoCategoriaDTOs
                {
                    IdCasoCategoria = caso.IdCasoCategoria,
                    IdLlamadaCategoria = caso.IdLlamadaCategoria,
                    //IdTipoHomologacionCategoria = caso.IdTipoHomologacionCategoria,
                    //IdHomologacionCategoria=caso.IdHomologacionCategoria,
                    Codigo = caso.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de casos." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<TipoHomologacionCategoriaDTOs>> GetTipoHomologacion()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "TIPOHOMOLOGACION");
                var tipohomologacion = await _uw.TipoHomologacionCategoria.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return tipohomologacion.Select(tipo => new TipoHomologacionCategoriaDTOs
                {
                    IdTipoHomologacionCategoria = tipo.IdTipoHomologacionCategoria,
                    Codigo = tipo.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de tipos homologacion." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<HomologacionCategoriaDTOs>> GetHomologacion()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "HOMOLOGACION");
                var homologacion = await _uw.HomologacionCategoria.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return homologacion.Select(homo => new HomologacionCategoriaDTOs
                {
                    IdHomologacionCategoria = homo.IdHomologacionCategoria,
                    IdLlamadaCategoria = homo.IdLlamadaCategoria,
                    IdCasoCategoria = homo.IdCasoCategoria,
                    Codigo = homo.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de homologacion." + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<CataTipoEnvioEmailDTOs>> GetTipoEnvioEmail()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "TIPO-ENVIO-EMAIL");

                var tipoEnvio = await _uw.CataTipoEnvioEmail.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return tipoEnvio.Select(tipo => new CataTipoEnvioEmailDTOs
                {
                    IdTipoEnvio = tipo.IdTipoEnvio,
                    Codigo = tipo.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de los Tipos de Envios:" + ex.Message, null, HttpStatusCode.Found);
            }
        }

        public async Task<List<SucursalZonaDTOs>> GetSucursalZonaFinanciera()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "SUCURSALZONA");

                var sucursal = await _uw.SucursalZona.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return sucursal.Select(sucursal => new SucursalZonaDTOs
                {
                    IdSucursal = sucursal.IdSucursal,
                    Sucursal = sucursal.Sucursal,
                    ZonaFinanciera =sucursal.ZonaFinanciera

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las Sucursales:" + ex.Message, null, HttpStatusCode.Found);
            }
        }

    }
}
