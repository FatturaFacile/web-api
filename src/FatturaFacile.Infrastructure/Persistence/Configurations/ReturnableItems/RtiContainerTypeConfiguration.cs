// <copyright file="RtiContainerTypeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiContainerType"/>.
/// </summary>
public sealed class RtiContainerTypeConfiguration : IEntityTypeConfiguration<RtiContainerType>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiContainerType> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_container_types");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.Category).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.TrackingMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PoolProvider).HasMaxLength(40);
        _ = builder.Property(e => e.DimensionsCm).HasMaxLength(60);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.BillingCycle).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TareWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.CapacityLiters).HasPrecision(12, 2);
        _ = builder.Property(e => e.ReplacementValue).HasPrecision(14, 2);
        _ = builder.Property(e => e.DepositAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.DefaultDailyDemurrageRate).HasPrecision(12, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.Category });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
