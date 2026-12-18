// <copyright file="ProductionOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingProductionOrder"/>.</summary>
public sealed class ProductionOrderConfiguration : IEntityTypeConfiguration<ManufacturingProductionOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingProductionOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_production_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.OrderNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(6100);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.OrderNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId });
        _ = builder.Property(e => e.ProjectId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
