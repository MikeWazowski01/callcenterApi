using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface ICatalagosService
    {
        Task<List<CatalagosSIAFIDDTO>> GetPais();
        Task<List<CatalagosEstadoSIAFIDDTO>> GetEstados();
        Task<List<CatalagosMunicipioSIAFIDDTO>> GetMunicipios(string TADEPCOD);
        Task<List<CatalagosLocalidadSIAFIDDTO>> GetLocalidades(string TAMUNCOD, string TADEPCOD);
        Task<List<CataAgenteResponsableDTOs>> GetCataResponsables();
        Task<List<CataTipoSeguimientoDTOs>> GetTipoSeguimiento();
        Task<List<MotivoLlamadaDTOs>> GetMotivoLlamada();
        Task<List<CasoCategoriaDTOs>> GetCasoCategoria();
        Task<List<TipoHomologacionCategoriaDTOs>> GetTipoHomologacion();
        Task<List<HomologacionCategoriaDTOs>> GetHomologacion();
        Task<List<FechaHoraDTOs>> GetFechaHora();
        Task<List<TipoMotivoAtrasoDTOs>> GetTipoMotivoAtraso();
        Task<List<CataTipoEnvioEmailDTOs>> GetTipoEnvioEmail();
        Task<List<SucursalZonaDTOs>> GetSucursalZonaFinanciera();
    }
}
