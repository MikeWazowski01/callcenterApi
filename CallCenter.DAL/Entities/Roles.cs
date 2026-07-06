using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Entities
{
    public class Roles
    {
        [Key]
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        //public bool Activo {  get; set; }
        public DateTime FechaRegistro { get; set; }
        //public int UsuarioRegistro { get; set; }
        //public DateTime FechaEdicion { get; set; }
        public string EstatusNombre { get; set; }
        public int Estatus { get; set; }
        [NotMapped]
        public int TotalRegistros { get; set; }

        public ICollection<UsuarioRol> UsuariosAsignados { get; set; }

    }
}
