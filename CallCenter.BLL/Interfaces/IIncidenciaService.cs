using Azure;
using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Interfaces
{
    public interface IIncidenciaService
    {
        Task<Pagination<List<IncidenciaDTOs>>> GetIncidencias(PaginacionIncidenciasDTOs valuesDTOs,int UserId);
        Task<List<GraficaIncidenciaDTOs>> GetGraficaIncidencia(FiltrosDashboardDTOs valuesDTOs, int IdUser);
        Task<CreateIncidenciaDTOs> AddIncidencia(CreateIncidenciaDTOs valuesDTOs, List<IFormFile> archivos, int userId);
        Task<CreateIncidenciaDTOs> GetIncidenciasbyId(int IdIncidencia, int userId);
        Task<CreateIncidenciaDTOs> EditIncidencia(CreateIncidenciaDTOs valuesDTOs, List<IFormFile> archivos, int userId);
        Task<List<IncidenciaResumenOperativo>> GetResumenOperativo(FiltrosDashboardDTOs valuesDTOs,int IdUser); 
        Task<int> DeleteIncidencia(int idIncidencia, int userId);
        Task<bool> ReenviarEmail(ReenviarEmailDTOs valuesDTOs, int userId);
    }
}
