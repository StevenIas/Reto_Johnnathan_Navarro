using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Usogarzas.Api.Domain;

namespace Usogarzas.Api.Infrastructure.Persistence.Configurations;

public sealed class TurnoConfiguration : IEntityTypeConfiguration<Turno>
{
    public void Configure(EntityTypeBuilder<Turno> builder)
    {
        builder.ToTable("Turnos");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.PredioCodigo).HasMaxLength(20).IsRequired();
        builder.Property(t => t.LateralCodigo).HasMaxLength(10).IsRequired();
        builder.Property(t => t.Inicio).HasConversion<UtcUnixMsConverter>();
        builder.Property(t => t.Fin).HasConversion<UtcUnixMsConverter>();
        builder.Property(t => t.RegistradoEn).HasConversion<UtcUnixMsConverter>();
        builder.Property(t => t.CaudalTomaLps).HasPrecision(9, 3);
        builder.Property(t => t.VolumenM3).HasPrecision(12, 2);
        builder.Property(t => t.Estado).HasConversion<string>().HasMaxLength(15);

        builder.HasOne<Predio>()
            .WithMany()
            .HasForeignKey(t => t.PredioCodigo)
            .OnDelete(DeleteBehavior.Restrict);

        // Carga del lateral por franja y turnos del predio por mes: ambas consultas filtran por rango de Inicio.
        builder.HasIndex(t => new { t.LateralCodigo, t.Inicio });
        builder.HasIndex(t => new { t.PredioCodigo, t.Inicio });
    }
}
