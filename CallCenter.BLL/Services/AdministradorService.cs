using CallCenter.BLL.DTOs;
using CallCenter.BLL.DTOs.Catalogos;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.Common.Methods;
using CallCenter.DAL.Entities;
using CallCenter.ToolsEF.UnitOfWork;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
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

        public async Task<long> RegistrarUsuario(RegistrarUsuarioAdministradorDTOs valuesDTO, int IdUsuario)
        {
            
             var usuario_existe = _uw.Usuario.GetData(d => d.Login == valuesDTO.Usuario);

             if (usuario_existe is not null)
             {
                  throw new ExceptionError($"Ya Existe un registro con este usuario", null, HttpStatusCode.Conflict);
             }

             byte[] pSalt, pHash;
             GeneratePassword.CreatePasswordHash(valuesDTO.Password, out pSalt, out pHash);

             var insert = new Usuario
             {
                 Login = valuesDTO.Usuario,
                 Password = pHash,
                 recoveryCode = pSalt,
                 NombreUsuario = valuesDTO.NombreUsuario.ToUpper(),
                 Email = valuesDTO.Email,
                 Activo = true,
                 Avatar = [],
                 PaswordValidado =false,
                 UsuarioRegistro = IdUsuario,
                 FechaRegistro = DateTime.Now,
                 UsuarioEdicion = IdUsuario,
                 FechaEdicion = DateTime.Now
             };
             _uw.Usuario.Add(insert);
             _uw.Save();
             if (insert.IdUsuario == 0) throw new Exception(message: "tuvimos un problema al crear el usuario. Inténtalo de nuevo.");
             else
             {
                 RegistrarRol(insert.IdUsuario, valuesDTO.IdRol, IdUsuario);
             } 
             return insert.IdUsuario;
          
        }

        public void RegistrarRol(int IdUsuario, int IdRol, int by)
        {

            var rol_existe = _uw.UsuarioRol.GetData(d => d.IdUsuario == IdUsuario);

            if (rol_existe is null)
            {
                var usuario_rol = new UsuarioRol
                {
                    IdUsuario = IdUsuario,
                    IdRol = IdRol,
                    UsuarioRegistro = by,
                    FechaRegistro = DateTime.Now,
                    UsuarioEdicion = by,
                    FechaEdicion = DateTime.Now
                };
                _uw.UsuarioRol.Add(usuario_rol);
              //  _uw.Save();
            }
            else
            {
                rol_existe.IdRol = IdRol;
                rol_existe.UsuarioEdicion = by;
                rol_existe.FechaEdicion = DateTime.Now;

                _uw.UsuarioRol.Update(rol_existe);
                
            }
            _uw.Save();

        }

        public long EditarUsuario(RegistrarUsuarioAdministradorDTOs valuesDTO, int IdUsuario)
        {
            var usuario_existe = _uw.Usuario.GetData(d => d.IdUsuario == valuesDTO.IdUsuario);

            if (usuario_existe is null)
            {
                throw new ExceptionError($"El usuario no esta registrado", null, HttpStatusCode.Conflict);
            }

            var usuario = _uw.Usuario.GetData(d => d.Login == valuesDTO.Usuario &&  d.IdUsuario != valuesDTO.IdUsuario);

            if (usuario is not null)
            {
                throw new ExceptionError($"Ya Existe un registro con este usuario", null, HttpStatusCode.Conflict);
            }

            byte[] pSalt, pHash;
            GeneratePassword.CreatePasswordHash(valuesDTO.Password, out pSalt, out pHash);


            usuario_existe.Login = valuesDTO.Usuario;
            if(valuesDTO.Password != "")
            {
                usuario_existe.Password = pHash;
                usuario_existe.recoveryCode = pSalt;
                usuario_existe.PaswordValidado = false;
            }
           
            usuario_existe.NombreUsuario = valuesDTO.NombreUsuario.ToUpper();
            usuario_existe.Email = valuesDTO.Email;
            usuario_existe.Activo = valuesDTO.Activo;            
            usuario_existe.UsuarioEdicion = IdUsuario;
            usuario_existe.FechaEdicion = DateTime.Now;

            _uw.Usuario.Update(usuario_existe);
           // _uw.Save();

            var rol_existe = _uw.UsuarioRol.GetData(d => d.IdUsuario == valuesDTO.IdUsuario);

            if(rol_existe is not null)
            {
                rol_existe.IdRol  = valuesDTO.IdRol;
                rol_existe.UsuarioEdicion = IdUsuario;
                rol_existe.FechaEdicion = DateTime.Now;
    
                _uw.UsuarioRol.Update(rol_existe);
               // _uw.Save();
            }
            else
            {
                var usuario_rol = new UsuarioRol
                {
                    IdUsuario = valuesDTO.IdUsuario,
                    IdRol = valuesDTO.IdRol,
                    UsuarioRegistro = IdUsuario,
                    FechaRegistro = DateTime.Now,
                    UsuarioEdicion = IdUsuario,
                    FechaEdicion = DateTime.Now
                };
                _uw.UsuarioRol.Add(usuario_rol);
               
            }

            _uw.Save();


            return usuario_existe.IdUsuario;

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
