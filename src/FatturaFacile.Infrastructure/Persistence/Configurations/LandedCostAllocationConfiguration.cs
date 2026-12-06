// <copyright file="LandedCostAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the allocations of the landed costs to the goods receipt lines.
/// </summary>
public sealed class LandedCostAllocationConfiguration : IEntityTypeConfiguration<LandedCostAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LandedCostAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_landed_cost_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.LandedCostId).IsRequired();
        _ = builder.Property(a => a.PurchaseReceiptId).IsRequired();
        _ = builder.Property(a => a.PurchaseReceiptLineId).IsRequired();
        _ = builder.Property(a => a.StockItemId);
        _ = builder.Property(a => a.BasisValue).HasPrecision(18, 4);
        _ = builder.Property(a => a.AllocatedAmount).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LandedCost>().WithMany().HasForeignKey(a => a.LandedCostId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseReceipt>().WithMany().HasForeignKey(a => a.PurchaseReceiptId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<PurchaseReceiptLine>().WithMany().HasForeignKey(a => a.PurchaseReceiptLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(a => a.LandedCostId);
    }
}
