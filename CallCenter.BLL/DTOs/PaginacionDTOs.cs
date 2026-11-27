using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class PaginacionIncidenciasDTOs
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime? FechaInicio { get; set; }
        public int Prioridad { get; set; }
        public int Sucursal { get; set; }
        public int Estatus { get; set; }
    }

    public class PaginacionUsuariosDTOs
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string Usuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public bool? Activo { get; set; }
        public DateTime? FechaRegistro { get; set; }
    }

    public class PaginacionClientesDTOs
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string GFCLINO1 { get; set; }
        public string GFCLIAP1 { get; set; }
        public string GFCLIAP2 { get; set; }
        public string GFCLICUR { get; set; }
        public string GFCLICAG { get; set; }
    }

    public class PaginacionRolesDTOs
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string NombreRol { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public bool? Estatus { get; set; }
        
    }

    public class PaginacionPrioridadesDTOs
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string Prioridad { get; set; }
        public string Color { get; set; }
        public bool? Activo { get; set; }
    }
    public class PaginacionCategoriasDTOs
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string Categoria { get; set; }
        public bool? Activo { get; set; }
    }

    public class PaginacionCondfiguracionDTOs
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string Valor { get; set; }
        public bool? Activo { get; set; }
    }

}
