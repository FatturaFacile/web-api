// <copyright file="PurchaseOrderDispatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the transmissions of the purchase orders to the suppliers.
/// </summary>
public sealed class PurchaseOrderDispatchConfiguration : IEntityTypeConfiguration<PurchaseOrderDispatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderDispatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_dispatches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.PurchaseOrderId).IsRequired();
        _ = builder.Property(d => d.Channel).HasMaxLength(50).IsRequired();
        _ = builder.Property(d => d.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(d => d.Recipient).HasMaxLength(PurchaseOrderDispatch.RecipientMaxLength);
        _ = builder.Property(d => d.MessageReference).HasMaxLength(100);
        _ = builder.Property(d => d.DispatchedAt);
        _ = builder.Property(d => d.DispatchedBy);
        _ = builder.Property(d => d.Metadata);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(d => d.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.PurchaseOrderId, d.DispatchedAt });
    }
}
