// <copyright file="TransferDiscrepancyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TransferDiscrepancy"/> to "transfer_discrepancies".
/// </summary>
public sealed class TransferDiscrepancyConfiguration : IEntityTypeConfiguration<TransferDiscrepancy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferDiscrepancy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("transfer_discrepancies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.TransferOrderId).IsRequired();
        _ = builder.Property(d => d.TransferOrderLineId).IsRequired();
        _ = builder.Property(d => d.StockItemId).IsRequired();
        _ = builder.Property(d => d.DiscrepancyQty).HasPrecision(18, 4);
        _ = builder.Property(d => d.ShortageQty).HasPrecision(18, 4);
        _ = builder.Property(d => d.DamageQty).HasPrecision(18, 4);
        _ = builder.Property(d => d.DiscrepancyReason).HasMaxLength(TransferOrderLine.ReasonMaxLength);
        _ = builder.Property(d => d.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(d => d.ResolvedBy);
        _ = builder.Property(d => d.ResolvedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TransferOrder>().WithMany().HasForeignKey(d => d.TransferOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TransferOrderLine>().WithMany().HasForeignKey(d => d.TransferOrderLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(d => d.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(d => new { d.TransferOrderId, d.Status });
    }
}
