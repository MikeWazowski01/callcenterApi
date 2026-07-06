using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs.Catalogos
{
    public class UpdatePasswordValidateDTOs
    {
        public string usuario { get; set; }
        public string passwordAnterior { get; set; }
        [Required]
        // Explicación:
        // (?=.*\d)        -> Al menos un número
        // (?=.*[^a-zA-Z0-9]) -> Al menos un carácter que NO sea letra ni número (cualquier signo)
        // .{8,}           -> Cualquier combinación de caracteres, con un mínimo de 8
        [RegularExpression(@"^(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$",
    ErrorMessage = "La contraseña debe tener al menos 8 caracteres, incluir un número y un signo especial.")]
        public string passwordNuevo { get; set; }
        [Required]
        // Explicación:
        // (?=.*\d)        -> Al menos un número
        // (?=.*[^a-zA-Z0-9]) -> Al menos un carácter que NO sea letra ni número (cualquier signo)
        // .{8,}           -> Cualquier combinación de caracteres, con un mínimo de 8

        [RegularExpression(@"^(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$",
            ErrorMessage = "La contraseña debe tener al menos 8 caracteres, incluir un número y un signo especial.")]
        public string passwordValidar { get; set; }

    }
}
