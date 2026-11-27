using CallCenter.BLL.DTOs;
using Encryptacion.Interface;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CallCenter.Api.Configuration
{
    public class JWTConfiguration
    {
        public static string GetToken(List<MenuDTOs> menu ,DetalleUsuarioLoginDTO detalleUsuario, IConfiguration config, IDesencryptacionService desencryptacionService, bool isAPP = false)
        {
            string config_subject = desencryptacionService.DesencryptarValor(config["ConfigApi:Subject"], config["ConfigSecret:Key"]);
            string config_key = desencryptacionService.DesencryptarValor(config["ConfigApi:Key"], config["ConfigSecret:Key"]);
            string config_issuer = desencryptacionService.DesencryptarValor(config["ConfigApi:Issuer"], config["ConfigSecret:Key"]);
            string config_audience = desencryptacionService.DesencryptarValor(config["ConfigApi:Audience"], config["ConfigSecret:Key"]);
            var claims = new List<Claim>
            {
               

                        new Claim(JwtRegisteredClaimNames.Sub, config_subject),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        //new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                        new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),  ClaimValueTypes.Integer64),
                        new Claim("IdUsuario", detalleUsuario.IdUsuario.ToString()),
                        new Claim("NombreUsuario", detalleUsuario.NombreUsuario),
                        new Claim("Email", detalleUsuario.Email),
                        new Claim("UserName",detalleUsuario.Usuario),
                        new Claim("Menu", JsonConvert.SerializeObject(menu)),
            };


            //var rawKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["ConfigApi:Key"]));//config["ConfigApi:Key"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config_key));
            var signIn = new SigningCredentials( key,  SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config_issuer,
                audience: config_audience,
                claims,
                //expires: isAPP ? DateTime.MaxValue :  (detalleUsuario.singleMenu ? DateTime.UtcNow.AddHours(2) : DateTime.UtcNow.AddMinutes(detalleUsuario.isSecond ? 120 : 15)),
                expires: DateTime.UtcNow.AddMinutes(120),
                signingCredentials: signIn);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
