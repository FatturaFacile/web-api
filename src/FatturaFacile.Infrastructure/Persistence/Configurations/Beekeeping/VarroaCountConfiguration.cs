// <copyright file="VarroaCountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="VarroaCount"/> to the bee_varroa_counts table.</summary>
public sealed class VarroaCountConfiguration : IEntityTypeConfiguration<VarroaCount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VarroaCount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_varroa_counts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CountType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.MitesPerDay).HasPrecision(8, 2);
        _ = builder.HasOne<Hive>().WithMany().HasForeignKey(e => e.HiveId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<VarroaTreatment>().WithMany().HasForeignKey(e => e.TreatmentId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.HiveId, e.CountedOn });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
