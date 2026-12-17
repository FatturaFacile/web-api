// <copyright file="ManufacturingSubcontractOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingSubcontractOrder"/>.</summary>
public sealed class ManufacturingSubcontractOrderConfiguration : IEntityTypeConfiguration<ManufacturingSubcontractOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingSubcontractOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_subcontract_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SubcontractNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.ReceivedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScrappedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.Notes).HasMaxLength(5000);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId, e.Status });
    }
}
