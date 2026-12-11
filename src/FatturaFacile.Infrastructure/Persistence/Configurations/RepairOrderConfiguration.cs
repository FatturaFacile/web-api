// <copyright file="RepairOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RepairOrder"/> to "repair_orders".
/// </summary>
public sealed class RepairOrderConfiguration : IEntityTypeConfiguration<RepairOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RepairOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("repair_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RepairNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.StockSerialNumberId).IsRequired();
        _ = builder.Property(r => r.StockItemId).IsRequired();
        _ = builder.Property(r => r.ContactId).IsRequired();
        _ = builder.Property(r => r.PurchaseValue).HasPrecision(18, 2);
        _ = builder.Property(r => r.PurchaseCurrency).HasMaxLength(3);
        _ = builder.Property(r => r.IsUnderWarranty);
        _ = builder.Property(r => r.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.FaultDescription).HasMaxLength(RepairOrder.TextMaxLength).IsRequired();
        _ = builder.Property(r => r.Diagnosis).HasMaxLength(RepairOrder.TextMaxLength);
        _ = builder.Property(r => r.Resolution).HasMaxLength(RepairOrder.TextMaxLength);
        _ = builder.Property(r => r.LabourAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.PartsAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.ReceivedAt);
        _ = builder.Property(r => r.DeliveredAt);
        _ = builder.Property(r => r.InvoiceId);
        _ = builder.Property(r => r.InvoicedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockSerialNumber>().WithMany().HasForeignKey(r => r.StockSerialNumberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(r => r.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(r => r.ContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => r.Status);
        _ = builder.HasIndex(r => r.ContactId);
        _ = builder.HasIndex(r => r.InvoiceId);
    }
}
