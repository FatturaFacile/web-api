// <copyright file="RetailStockReservationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailStockReservation"/>.</summary>
public sealed class RetailStockReservationConfiguration : IEntityTypeConfiguration<RetailStockReservation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailStockReservation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_stock_reservations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.Channel).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Reference).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.Reference });
    }
}
