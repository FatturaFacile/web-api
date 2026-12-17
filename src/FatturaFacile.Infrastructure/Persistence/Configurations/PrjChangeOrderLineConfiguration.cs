// <copyright file="PrjChangeOrderLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjChangeOrderLine"/>.</summary>
public sealed class PrjChangeOrderLineConfiguration : IEntityTypeConfiguration<PrjChangeOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjChangeOrderLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_change_order_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ChangeOrderId);
        _ = builder.Property(e => e.CostCategory).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.QuantityDelta).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitCostDelta).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalCostDelta).HasPrecision(18, 2);
        _ = builder.Property(e => e.RevenueDelta).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChangeOrderId });
    }
}
