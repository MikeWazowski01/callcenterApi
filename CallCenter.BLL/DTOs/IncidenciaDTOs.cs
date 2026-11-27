using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class IncidenciaDTOs
    {
        public int IdIncidencia { get; set; }
        public string NoCliente { get; set; }
        public string Persona { get; set; }
        public bool EsCliente { get; set; }
        public string Folio { get; set; }
        public string IncidenciaDetalle { get; set; }
        public string FechaInicio { get; set; }
        public string HoraInicio { get; set; }
        public string FechaFin { get; set; }
        public string HoraFin { get; set; }
        public int Da {get;set;}
        public string IdResponsable { get; set; }
        public string NombreResponsable { get; set; }
        public string Prioridad { get; set; }
        public int IdPrioridad { get; set; }
        public string Estatus { get; set; }
        public int IdEstatus { get; set; }
        public string Categoria { get; set; }

        public int TotalRegistros { get; set; }

    }

    public class IncidenciaResponse
    {
        public List<IncidenciaDTOs> Datos { get; set; }
        public int TotalRegistros { get; set; }
    }

    public class CreateIncidenciaDTOs
    {
        public DatosPersonalesDTOs DatosPersonales { get; set; }
        public DatosCreditoDTOs DatosCredito { get; set; }
        public DatosIncidenciaDTOs DatosIncidencia { get; set; }
        public List<DatosAgenteAsignadoDTOs> DatosAgenteAsignado { get; set; }
        public List<DatosEvidenciasDTOs> DatosEvidencias { get; set; }
        public List<DatosSeguimientoDTOs> DatosSeguimientos { get; set; }
        public List<DatosVerificacionDTOs> DatosVerificacion { get; set; }
    }

    public class DatosPersonalesDTOs
    {
        public int IdPersona { get; set; }
        public int IdDireccion { get; set; }
        public string NoCliente { get; set; }
        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string INE { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Curp { get; set; }
        public string Pais { get; set; }
        public string Estado { get; set; }
        public string Municipio { get; set; }
        public string Localidad { get; set; }
        public string Direccion { get; set; }
        public bool EsCliente { get; set; }
        
        public string Sucursal { get; set; }

        public string ZonaFinanciera { get; set; }

    }

    public class DatosPersonalesEnviosEmailDTOs
    {
        public string Persona { get; set; }
        public string Prioridad { get; set; }
        public string Estatus { get; set; }
        public string Sucursal { get; set; }
    }
    public class DatosCreditoDTOs
    {
        public string Grupo { get; set; }
        public string Ciclo { get; set; }
        public string Oficial { get; set; }
        public string Sucursal { get; set; }
    }

    public class DatosIncidenciaDTOs
    {
        public int  IdIncidencia { get; set; }
        public string Folio { get; set; }
        public string Acuerdo { get; set; }
        public string Responsable { get; set; }
        public string NombreResponsable { get; set; }
        public int Categoria { get; set; }
        public string Compromiso { get; set; }
        public string Satisfaccion { get; set; }
        public int Estatus { get; set; }
        public string CodigoEstatus { get; set; }
        public string FechaFin { get; set; }
        public string FechaInicio { get; set; }
        public string HoraFin { get; set; }
        public string HoraInicio { get; set; }
        public string DescripcionIncidencia { get; set; }
        public string AnalisisOrigen { get; set; }
        public int Prioridad { get; set; }   
        public string TipoCategoria { get; set; }
        public int MotivoLlamada { get; set; }
        public int Caso { get; set; }
       // public int TipoHomologacion { get; set; }
        public int Homologacion { get; set; }
        public int TipoMotivoAtraso { get; set; }
        public string MotivoAtraso { get; set; }
        public string OtraLlamada { get; set; }

        public string IdMessageEmail { get; set; }

        public DateTime FechaFinalizacion { get; set; }

        public string CambioResponsable { get; set; }

        public string EmailResponsable { get; set; }

    }

    public class DatosAgenteAsignadoDTOs
    {
        public int IdAsignacionEnviada { get;set; }
        public int IdAsignacionIncidencia { get;set;}
        public string IdAgente { get; set; }
        public string Email { get; set; }
        public string NombreAgente { get; set; }
        public string Puesto { get; set; }
        public string Sucursal { get; set; }
        public bool Activo { get; set; }
        public bool EmailEnviado { get; set; }
        public string TipoEnvio { get; set; }
        public int IdTipoEnvio { get; set; }
    }

    public class DatosEvidenciasDTOs
    {
        public int IdArchivo { get; set; }
        public string NombreArchivo { get; set; }
        public string Tipo { get; set; }
        public string Ruta { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string? base64 { get; set; }
        public bool Activo { get; set; }
    }

    public class DatosSeguimientoDTOs
    {
        public int IdSeguimiento { get; set; }
        public int IdIncidencia { get; set;}
        public DateTime FechaRegistro { get; set; }
        public string Descripcion { get; set; }

       // public int TipoSeguimiento { get; set; }
        public string Registro { get; set; }
        public string Tipo { get; set; }
        public string Categoria { get; set; }
        public bool Reenvio { get; set; }
    }

    public class DatosVerificacionDTOs
    {
        public int IdVerificacion { get; set; }
        public int IdIncidencia { get; set; }
        public int DiaVerificacion { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }        
        public bool Activo { get; set; }

    }
}
