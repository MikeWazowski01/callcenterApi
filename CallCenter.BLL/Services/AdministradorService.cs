using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Methods;
using CallCenter.DAL.Entities;
using CallCenter.ToolsEF.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class AdministradorService : IAdministradorService
    {
        private readonly IUnitOfWork _uw;

        public AdministradorService(IUnitOfWork uw) { _uw = uw; }

        public long RegistrarUsuario(RegistrarUsuarioAdministradorDTOs valuesDTO)
        {
            var usuario_existe = _uw.Usuario.GetData(d => d.Login == valuesDTO.Usuario);

            if (usuario_existe is not null)
            {
                 throw new ExceptionError($"Ya Existe un registro con este usuario", null, HttpStatusCode.Conflict);
            }

            byte[] pSalt, pHash;
            GeneratePassword.CreatePasswordHash(valuesDTO.password, out pSalt, out pHash);

            var insert = new Usuario
            {
                Login = valuesDTO.Usuario,
                Password = pHash,
                recoveryCode = pSalt,
                NombreUsuario = valuesDTO.NombreUsuario,
                Email = valuesDTO.Email,
                Activo = true,
                Avatar = [],
                PaswordValidado =false,
                UsuarioRegistro = 1,
                FechaRegistro = DateTime.Now,
                UsuarioEdicion = 1,
                FechaEdicion = DateTime.Now
            };
            _uw.Usuario.Add(insert);
            _uw.Save();
            if(insert.IdUsuario == 0)throw new Exception(message: "tuvimos un problema al crear el usuario. Inténtalo de nuevo.");

            return insert.IdUsuario;
        }

        public long UpdatePasswordUsuario(UpdatePasswordValidateDTOs valuesDTO)
        {
            var usuario_existe = _uw.Usuario.GetData(d => d.Login == valuesDTO.usuario && d.Activo == true);

            if (usuario_existe is null)
            {
                throw new ExceptionError($"No se encontro datos con este usuario..", null, HttpStatusCode.Conflict);
            }

            if (GeneratePassword.VerifyPasswordHash(valuesDTO.passwordAnterior, usuario_existe.Password, usuario_existe.recoveryCode))
            {
                if (usuario_existe.Activo)
                {

                    byte[] pSalt, pHash;
                    GeneratePassword.CreatePasswordHash(valuesDTO.passwordNuevo, out pSalt, out pHash);

                    usuario_existe.Password = pHash;
                    usuario_existe.recoveryCode = pSalt;
                    usuario_existe.PaswordValidado = true;
                    usuario_existe.UsuarioEdicion = usuario_existe.IdUsuario;
                    usuario_existe.FechaEdicion = DateTime.Now;

                    _uw.Usuario.Update(usuario_existe);
                    _uw.Save();
                    if (usuario_existe.IdUsuario == 0) throw new Exception(message: "Tuvimos un problema al actualizar el usuario. Inténtalo de nuevo.");

                    return usuario_existe.IdUsuario;

                }
                else
                {
                    throw new ExceptionError("El usuario esta Inactivo, Es necesario contactar al administrador..", null, HttpStatusCode.Unauthorized);
                }

            }
            else
            {
                throw new Exception(message: "La contraseña Anterior no es la correcta...");
            }

            
        }
    }
}
