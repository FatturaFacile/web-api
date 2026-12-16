// <copyright file="AbcActivityPoolConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AbcActivityPool"/> to the Laravel table "abc_activity_pools".</summary>
public sealed class AbcActivityPoolConfiguration : IEntityTypeConfiguration<AbcActivityPool>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AbcActivityPool> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("abc_activity_pools");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.ActivityType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.TotalActivityCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalDriverVolume).HasPrecision(18, 6);
        _ = builder.Property(e => e.CalculatedRatePerDriverUnit).HasPrecision(18, 6);
        _ = builder.Property(e => e.StandardRatePerDriverUnit).HasPrecision(18, 6);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.DriverId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
