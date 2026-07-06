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
    public class CategoriaConfig : IEntityTypeConfiguration<Categorias>
    {
        public void Configure(EntityTypeBuilder<Categorias> builder)
        {
            builder.HasOne(t => t.usuarioRegistro).WithMany(t => t.UsuarioCategoriaRegistro).HasForeignKey(t => t.UsuarioRegistro).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.usuarioEdito).WithMany(t => t.UsuarioCategoriaEdito).HasForeignKey(t => t.UsuarioEdicion).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
