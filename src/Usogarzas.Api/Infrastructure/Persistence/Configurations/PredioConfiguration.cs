using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Usogarzas.Api.Domain;

namespace Usogarzas.Api.Infrastructure.Persistence.Configurations;

public sealed class PredioConfiguration : IEntityTypeConfiguration<Predio>
{
    public void Configure(EntityTypeBuilder<Predio> builder)
    {
        builder.ToTable("Predios");
        builder.HasKey(p => p.Codigo);

        builder.Property(p => p.Codigo).HasMaxLength(20);
        builder.Property(p => p.UsuarioId).HasMaxLength(20).IsRequired();
        builder.Property(p => p.LateralCodigo).HasMaxLength(10).IsRequired();
        builder.Property(p => p.Tramo).HasConversion<string>().HasMaxLength(10);
        builder.Property(p => p.AreaHa).HasPrecision(9, 2);
        builder.Property(p => p.AsignacionMensualM3).HasPrecision(12, 2);

        builder.HasIndex(p => p.UsuarioId);
    }
}
