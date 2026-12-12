// <copyright file="InventoryLandedCostReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryLandedCostReceipt"/> to "inventory_landed_cost_receipts".
/// </summary>
public sealed class InventoryLandedCostReceiptConfiguration : IEntityTypeConfiguration<InventoryLandedCostReceipt>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<InventoryLandedCostReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_landed_cost_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId).IsRequired();
        _ = builder.Property(e => e.PurchaseReceiptId).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryLandedCostDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.DocumentId);
        _ = builder.HasIndex(e => e.PurchaseReceiptId);
    }
}
