using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;


namespace CallCenter.BLL.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDTOs>> GetCategorias();
    }
}
