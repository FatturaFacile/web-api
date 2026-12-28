// <copyright file="HiveInspectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="HiveInspection"/> to the bee_inspections table.</summary>
public sealed class HiveInspectionConfiguration : IEntityTypeConfiguration<HiveInspection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<HiveInspection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_inspections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Weather).HasMaxLength(30);
        _ = builder.Property(e => e.TemperatureC).HasPrecision(4, 1);
        _ = builder.Property(e => e.FeedingType).HasMaxLength(20);
        _ = builder.Property(e => e.FeedingKg).HasPrecision(6, 2);
        _ = builder.Property(e => e.AlertsJson).HasColumnName("alerts").IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Hive>().WithMany().HasForeignKey(e => e.HiveId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Apiary>().WithMany().HasForeignKey(e => e.ApiaryId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.HiveId, e.InspectedAt });
    }
}
