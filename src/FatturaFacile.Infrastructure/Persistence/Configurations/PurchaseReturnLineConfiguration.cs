// <copyright file="PurchaseReturnLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the lines of the goods sent back to suppliers.
/// </summary>
public sealed class PurchaseReturnLineConfiguration : IEntityTypeConfiguration<PurchaseReturnLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseReturnLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_return_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.PurchaseReturnId).IsRequired();
        _ = builder.Property(l => l.PurchaseOrderLineId).IsRequired();
        _ = builder.Property(l => l.PurchaseReceiptLineId);
        _ = builder.Property(l => l.QuantityReturned).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(l => l.Reason).HasMaxLength(PurchaseReturnLine.ReasonMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseReturn>().WithMany().HasForeignKey(l => l.PurchaseReturnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderLine>().WithMany().HasForeignKey(l => l.PurchaseOrderLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.PurchaseReturnId);
    }
}
