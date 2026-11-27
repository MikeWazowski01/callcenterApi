using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.Common.Helpers.Response;


namespace CallCenter.BLL.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDTOs>> GetCategorias();
        Task<Pagination<List<CategoriaListDTOs>>> GetListCategoria(PaginacionCategoriasDTOs valuesDTOs);
        long EditarCategoria(RegistrarEditarCategoraiDTOs valuesDTO, int IdUsuario);
        long RegistrarCategoria(RegistrarEditarCategoraiDTOs valuesDTO, int IdUsuario);
    }
}
