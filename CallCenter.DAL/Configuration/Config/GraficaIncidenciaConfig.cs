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
    public class GraficaIncidenciaConfig : IEntityTypeConfiguration<GraficaIncidenciaConfig>
    {
        public void Configure(EntityTypeBuilder<GraficaIncidenciaConfig> builder)
        {
            builder.HasNoKey();
        }
    }
}
