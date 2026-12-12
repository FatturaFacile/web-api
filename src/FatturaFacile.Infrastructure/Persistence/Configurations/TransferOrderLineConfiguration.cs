// <copyright file="TransferOrderLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TransferOrderLine"/> to "transfer_order_lines".
/// </summary>
public sealed class TransferOrderLineConfiguration : IEntityTypeConfiguration<TransferOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferOrderLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("transfer_order_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.TransferOrderId).IsRequired();
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.LotId);
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityShipped).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityDamaged).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscrepancyQty).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscrepancyReason).HasMaxLength(TransferOrderLine.ReasonMaxLength);
        _ = builder.Ignore(l => l.Outstanding);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TransferOrder>().WithMany().HasForeignKey(l => l.TransferOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.LotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.TransferOrderId);
    }
}
