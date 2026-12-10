// <copyright file="StockLotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockLot"/> to "stock_lots".
/// </summary>
public sealed class StockLotConfiguration : IEntityTypeConfiguration<StockLot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockLot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_lots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.LotNumber).HasMaxLength(StockLot.LotNumberMaxLength).IsRequired();
        _ = builder.Property(l => l.SupplierLotNumber).HasMaxLength(StockLot.LotNumberMaxLength);
        _ = builder.Property(l => l.ManufacturingDate);
        _ = builder.Property(l => l.ExpirationDate);
        _ = builder.Property(l => l.BestBeforeDate);
        _ = builder.Property(l => l.ReceivedAt);
        _ = builder.Property(l => l.IsQuarantined);
        _ = builder.Property(l => l.ComplianceStatus).HasMaxLength(50);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.StockItemId, l.LotNumber });
        _ = builder.HasIndex(l => l.ExpirationDate);
    }
}
