using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IUnitOfWork _uw;

        public CategoriaService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<CategoriaDTOs>> GetCategorias()
        {
            try
            {
                var param = new SqlParameter("@Opcion", "CATEGORIAS");
                var categoria = await _uw.Categorias.ExecuteStoredProcedureAsync("EXEC uspGetCatalogos @Opcion", param);

                return categoria.Select(categoria => new CategoriaDTOs
                {
                    IdCategoria = categoria.IdCategoria,
                    Codigo = categoria.Codigo

                }).ToList();

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar las opciones de Categorias." + ex.Message, null, HttpStatusCode.Found);
            }
        }
    }
}
