// <copyright file="OptimizationPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="OptimizationPolicy"/>.</summary>
public sealed class OptimizationPolicyConfiguration : IEntityTypeConfiguration<OptimizationPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OptimizationPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_optimization_policies");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.AbcCriterion).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ServiceLevels).HasMaxLength(2000).IsRequired();
        _ = builder.Property(e => e.OrderingCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.HoldingCostRatePct).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
