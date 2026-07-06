using CallCenter.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Configuration.Config
{
    public class UsuarioRolConfig: IEntityTypeConfiguration<UsuarioRol>
    {
        public void Configure(EntityTypeBuilder<UsuarioRol> builder)
        {
            builder.HasOne(t=>t.Roles).WithMany(t=>t.UsuariosAsignados).HasForeignKey(t=>t.IdRol).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.Usuario).WithMany(t => t.RolesAsignados).HasForeignKey(t => t.IdUsuario).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.usuarioRegistro).WithMany(t => t.UsuarioRolRegistro).HasForeignKey(t => t.UsuarioRegistro).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.usuarioEdito).WithMany(t => t.UsuarioRolEdito).HasForeignKey(t => t.UsuarioEdicion).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
