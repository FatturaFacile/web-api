// <copyright file="ProductionOrderLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionOrderLine"/>.</summary>
public sealed class ProductionOrderLineConfiguration : IEntityTypeConfiguration<ProductionOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionOrderLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_production_order_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.IssueMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId });
    }
}
