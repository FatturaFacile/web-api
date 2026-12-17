// <copyright file="ManufacturingSubcontractLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingSubcontractLine"/>.</summary>
public sealed class ManufacturingSubcontractLineConfiguration : IEntityTypeConfiguration<ManufacturingSubcontractLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingSubcontractLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_subcontract_order_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ItemId).HasColumnName("mfg_item_id");
        _ = builder.Property(e => e.QuantitySent).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityConsumed).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityReturned).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.SubcontractOrderId });
    }
}
