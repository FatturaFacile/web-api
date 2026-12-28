// <copyright file="RetailReturnLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailReturnLine"/>.</summary>
public sealed class RetailReturnLineConfiguration : IEntityTypeConfiguration<RetailReturnLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailReturnLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_return_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RetailReturnId);
        _ = builder.Property(e => e.PosSaleItemId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.NetAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.RetailReturnId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PosSaleItemId });
    }
}
