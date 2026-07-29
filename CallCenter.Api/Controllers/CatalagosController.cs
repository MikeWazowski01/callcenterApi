using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Helpers.Response;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace CallCenter.Api.Controllers
{

    [Route("api/v1/[Controller]")]
    [Authorize]
    public class CatalagosController: ControllerBase
    {
        private readonly ICatalagosService _catalogoService;
        private readonly IConfiguration _config;

        public CatalagosController(ICatalagosService catalogoService, IConfiguration config)
        {
            _catalogoService = catalogoService;
            _config = config;
        }

     
        [HttpGet("get-pais")]
        public async Task<ActionResult<Response<List<CatalagosSIAFIDDTO>>>> GetPais()
        {

         //   validar();
           /* var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            Console.WriteLine("Authorization Header: " + authHeader);
            string token = "";
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                token = authHeader.Substring("Bearer ".Length).Trim();
            }

            // lo puedes tomar de Request.Headers["Authorization"]
            if (token.StartsWith("Bearer "))
                token = token.Substring(7);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // Mostrar claims
            Console.WriteLine("Issuer (iss): " + jwtToken.Issuer);
            Console.WriteLine("Audience (aud): " + string.Join(", ", jwtToken.Audiences));

            */
            return new Response<List<CatalagosSIAFIDDTO>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetPais()
            };

        }

        /*
        public void validar()
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                Console.WriteLine("Authorization Header: " + authHeader);

            string token = authHeader.Substring("Bearer ".Length).Trim();

            string validIssuer = "CONSERVA_CALL_CENTER";
            string validAudience = "API_CONSERVA_CALL_CENTER";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("dkL29vK8s-CNSV2025-MX-xtvW1zR8mNcD4l"));
            var validationParams = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = validIssuer,
                ValidAudience = validAudience,
                IssuerSigningKey = key,
                ClockSkew = TimeSpan.Zero
            };

            var handler = new JwtSecurityTokenHandler();
            try
            {
                var principal = handler.ValidateToken(token, validationParams, out var validatedToken);
                 Ok("Token válido ✔");
            }
            catch (Exception ex)
            {
                 
            }
        }*/

        [HttpGet("get-estados")]
        public async Task<ActionResult<Response<List<CatalagosEstadoSIAFIDDTO>>>> GetEstados()
        {

            return new Response<List<CatalagosEstadoSIAFIDDTO>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetEstados()
            };
        }
        [HttpGet("get-municipios")]
        public async Task<ActionResult<Response<List<CatalagosMunicipioSIAFIDDTO>>>> GetMunicipios([FromQuery] string TADEPCOD)
        {

            return new Response<List<CatalagosMunicipioSIAFIDDTO>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetMunicipios(TADEPCOD)
            };
        }

        [HttpGet("get-localidades")]
        public async Task<ActionResult<Response<List<CatalagosLocalidadSIAFIDDTO>>>> GetLocalidades([FromQuery] string TAMUNCOD, string TADEPCOD)
        {

            return new Response<List<CatalagosLocalidadSIAFIDDTO>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetLocalidades(TAMUNCOD, TADEPCOD)
            };
        }

        [HttpGet("get-responsables")]
        public async Task<ActionResult<Response<List<CataAgenteResponsableDTOs>>>> GetCataResponsables()
        {

            return new Response<List<CataAgenteResponsableDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetCataResponsables()
            };
        }

        [HttpGet("get-tiposeguimiento")]
        public async Task<ActionResult<Response<List<CataTipoSeguimientoDTOs>>>> GetTipoSeguimiento()
        {

            return new Response<List<CataTipoSeguimientoDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetTipoSeguimiento()
            };
        }

        [HttpGet("get-motivollamada")]
        public async Task<ActionResult<Response<List<MotivoLlamadaDTOs>>>> GetMotivoLlamada()
        {

            return new Response<List<MotivoLlamadaDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetMotivoLlamada()
            };
        }

        [HttpGet("get-casocategoria")]
        public async Task<ActionResult<Response<List<CasoCategoriaDTOs>>>> GetCasoCategoria()
        {

            return new Response<List<CasoCategoriaDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetCasoCategoria()
            };
        }

        [HttpGet("get-tipohomologacion")]
        public async Task<ActionResult<Response<List<TipoHomologacionCategoriaDTOs>>>> GetTipoHomologacion()
        {

            return new Response<List<TipoHomologacionCategoriaDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetTipoHomologacion()
            };
        }

        [HttpGet("get-homologacion")]
        public async Task<ActionResult<Response<List<HomologacionCategoriaDTOs>>>> GetHomologacion()
        {

            return new Response<List<HomologacionCategoriaDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetHomologacion()
            };
        }

        [HttpGet("get-fechaHora")]
        public async Task<ActionResult<Response<List<FechaHoraDTOs>>>> GetFechaHora()
        {

            return new Response<List<FechaHoraDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetFechaHora()
            };

        }

        [HttpGet("get-tipoMotivoAtraso")]
        public async Task<ActionResult<Response<List<TipoMotivoAtrasoDTOs>>>> GetTipoMotivoAtraso()
        {

            return new Response<List<TipoMotivoAtrasoDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetTipoMotivoAtraso()
            };

        }

        [HttpGet("get-TipoEnvioEmail")]
        public async Task<ActionResult<Response<List<CataTipoEnvioEmailDTOs>>>> GetTipoEnvioEmail()
        {

            return new Response<List<CataTipoEnvioEmailDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetTipoEnvioEmail()
            };

        }

        [HttpGet("get-SucursalZonaFinanciera")]
        public async Task<ActionResult<Response<List<SucursalZonaDTOs>>>> GetSucursalZonaFinanciera()
        {

            return new Response<List<SucursalZonaDTOs>>
            {
                message = "OK",
                showMessage = true,
                data = await _catalogoService.GetSucursalZonaFinanciera()
            };

        }
    }
}
