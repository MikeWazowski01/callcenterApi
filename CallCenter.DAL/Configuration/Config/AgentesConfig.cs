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
    public class AgentesConfig : IEntityTypeConfiguration<Agentes>
    {
        public void Configure(EntityTypeBuilder<Agentes> builder)
        {
           // builder.HasOne(t => t.usuarioRegistro).WithMany(t => t.UsuarioAgentesRegistro).HasForeignKey(t => t.UsuarioRegistro).OnDelete(DeleteBehavior.Restrict);
            //builder.HasOne(t => t.usuarioEdito).WithMany(t => t.UsuarioAgentesEdito).HasForeignKey(t => t.UsuarioEdicion).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
