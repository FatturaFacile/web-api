// <copyright file="PurchaseOrderReminderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the reminders sent to suppliers about overdue purchase orders.
/// </summary>
public sealed class PurchaseOrderReminderConfiguration : IEntityTypeConfiguration<PurchaseOrderReminder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderReminder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_reminders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.PurchaseOrderId).IsRequired();
        _ = builder.Property(r => r.Level);
        _ = builder.Property(r => r.Channel).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.Trigger).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.DaysOverdue);
        _ = builder.Property(r => r.OverdueLineIds).IsRequired();
        _ = builder.Property(r => r.MessageReference).HasMaxLength(100);
        _ = builder.Property(r => r.SentAt);
        _ = builder.Property(r => r.SentBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(r => r.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.PurchaseOrderId, r.SentAt });
    }
}
