// <copyright file="TransferOrderLineLotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TransferOrderLineLot"/> to "transfer_order_line_lots".
/// </summary>
public sealed class TransferOrderLineLotConfiguration : IEntityTypeConfiguration<TransferOrderLineLot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferOrderLineLot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("transfer_order_line_lots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.TransferOrderLineId).IsRequired();
        _ = builder.Property(l => l.LotId);
        _ = builder.Property(l => l.QuantityShipped).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityResolved).HasPrecision(18, 4);
        _ = builder.Ignore(l => l.Open);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TransferOrderLine>().WithMany().HasForeignKey(l => l.TransferOrderLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.LotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.TransferOrderLineId);
    }
}
