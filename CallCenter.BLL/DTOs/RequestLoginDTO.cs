using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.DTOs
{
    public class DetalleUsuarioLoginDTO
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string Email { get; set; }
        public string NombreUsuario { get; set; }
        public bool PassworValidado { get; set; }
        /*public bool singleMenu { get; set; }
        public bool isSecond { get; set; }
        public string sourceImageProfile { get; set; }
        public long sourceTypeId { get; set; }
        public List<long> rolIds { get; set; }
        public string tokenAppMobile { get; set; }
        public string? language { get; set; }
        public string? assetId { get; set; }*/

    }
    public class RequestLoginDTO
    {
        public string usuario { get; set; }
        public string password { get; set; }
    }

    public class ResponseLoginDTO
    {
        public string token { get; set; }
        public string NombreUsuario { get; set; }
        public string Email { get; set; }
        public string Permisos { get; set; }
        /*public bool menu { get; set; }
        public string rol { get; set; }*/
    }
    public class RegisterNewPaasswordDTO
    {
        public RegisterNewPaasswordDTO(string usuario)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrWhiteSpace(usuario)) throw new CallCenter.Common.Exceptions.ExceptionError("Email is null", "", System.Net.HttpStatusCode.BadRequest);
            this.usuario = usuario.ToLower();
        }

        [EmailAddress, RegularExpression("[a-zA-Z0-9!#$%&'*_+-]([\\.]?[a-zA-Z0-9!#$%&'*_+-])+@[a-zA-Z!#$%&'*_+-]+(\\.[a-zA-Z!#$%&'*_+-]{2,4}){1,2}")]
        public string usuario { get; set; }
        [Required]
        public string recoveryCode { get; set; }
        [MinLength(8), Required]
        public string newPassword { get; set; }
    }
}
