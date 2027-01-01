// <copyright file="RtiSanitationCycleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiSanitationCycle"/>.
/// </summary>
public sealed class RtiSanitationCycleConfiguration : IEntityTypeConfiguration<RtiSanitationCycle>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiSanitationCycle> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_sanitation_cycles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CycleType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PreviousHazardOrAllergen).HasMaxLength(1000);
        _ = builder.Property(e => e.CertificateNumber).HasMaxLength(80);
        _ = builder.Property(e => e.PerformedBy).HasMaxLength(160);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.UnitId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
