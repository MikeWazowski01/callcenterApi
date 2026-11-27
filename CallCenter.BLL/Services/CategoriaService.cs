using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Helpers.Response;
using CallCenter.DAL.Entities;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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


        public async Task<Pagination<List<CategoriaListDTOs>>> GetListCategoria(PaginacionCategoriasDTOs valuesDTOs)
        {
            try
            {
                int totalRegistros = 0;
                var param = new[]
                {
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = valuesDTOs.PageNumber },
                     new SqlParameter("@PageSize", SqlDbType.Int) { Value = valuesDTOs.PageSize },
                     new SqlParameter("@Categoria", SqlDbType.VarChar,30) { Value =valuesDTOs.Categoria},
                     new SqlParameter("@Activo", SqlDbType.Bit) { Value =valuesDTOs.Activo ?? (object)DBNull.Value },

                };

                var categorias = await _uw.Categorias.ExecuteStoredProcedureAsync("EXEC uspGetCategorias @PageNumber,@PageSize,@Categoria,@Activo", param);

                var lista = categorias.Select(categoria =>
                {
                    totalRegistros = categoria.TotalRegistros;

                    return new CategoriaListDTOs
                    {
                        IdCategoria = categoria.IdCategoria,
                        Codigo = categoria.Codigo,
                        Activo = categoria.Activo == true ? "ACTIVO" : "INACTIVO"
                    };
                }).ToList();

                int totalPages = (int)Math.Ceiling((double)totalRegistros / valuesDTOs.PageSize);
                int from = totalRegistros > 0 ? ((valuesDTOs.PageNumber - 1) * valuesDTOs.PageSize) + 1 : 0;

                return new Pagination<List<CategoriaListDTOs>>
                {
                    elements = lista,
                    page = valuesDTOs.PageNumber,
                    from = from,
                    totalPage = totalPages,
                    pageSize = valuesDTOs.PageSize,
                    totalRecords = totalRegistros
                };
            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las categorias: " + ex.Message, null, HttpStatusCode.Found);

            }

        }

        public long RegistrarCategoria(RegistrarEditarCategoraiDTOs valuesDTO, int IdUsuario)
        {
            var categoria_existe = _uw.Categorias.GetData(d => d.Codigo == valuesDTO.Codigo);

            if (categoria_existe is not null)
            {
                throw new ExceptionError($"Ya Existe un registro con este nombre", null, HttpStatusCode.Conflict);
            }


            var insert = new Categorias
            {
                Codigo = valuesDTO.Codigo.ToUpper(),
                Activo = true,
                UsuarioRegistro = IdUsuario,
                FechaRegistro = DateTime.Now,
                UsuarioEdicion = IdUsuario,
                FechaEdicion = DateTime.Now
            };
            _uw.Categorias.Add(insert);
            _uw.Save();
            if (insert.IdCategoria == 0) throw new Exception(message: "tuvimos un problema al crear la categoria. Inténtalo de nuevo.");

            return insert.IdCategoria;
        }
        public long EditarCategoria(RegistrarEditarCategoraiDTOs valuesDTO, int IdUsuario)
        {
            var categoria_existe = _uw.Categorias.GetData(d => d.IdCategoria == valuesDTO.IdCategoria);

            if (categoria_existe is null)
            {
                throw new ExceptionError($"La categoria no esta registrada", null, HttpStatusCode.Conflict);

            }

            var categoria = _uw.Categorias.GetData(d => d.Codigo == valuesDTO.Codigo && d.IdCategoria != valuesDTO.IdCategoria);

            if (categoria is not null)
            {
                throw new ExceptionError($"Ya Existe un registro con este nombre", null, HttpStatusCode.Conflict);
            }

            categoria_existe.Codigo = valuesDTO.Codigo.ToUpper();
            categoria_existe.Activo = valuesDTO.Activo;
            categoria_existe.UsuarioEdicion = IdUsuario;
            categoria_existe.FechaEdicion = DateTime.Now;

            _uw.Categorias.Update(categoria_existe);
            _uw.Save();


            return categoria_existe.IdCategoria;

        }
    }
}
