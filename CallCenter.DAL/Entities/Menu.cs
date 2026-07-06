using System.ComponentModel.DataAnnotations;

namespace CallCenter.DAL.Entities
{
    public class Menu
    {
        [Key]
        public int IdMenu {  get; set; }
        [Required(ErrorMessage ="El Nombre del Menu es Requerido")]
        public string NombreMenu { get; set; }
        public string Ruta { get; set; }
        public string Icon { get; set; }
        public int Orden { get; set; }
        public int? IdMenuPadre { get; set; }
       // public bool Checked { get; set; } = false;
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistro { get; set; }
        public DateTime FechaEdicion { get; set; }
        public int UsuarioEdicion { get; set; }
    }
}
