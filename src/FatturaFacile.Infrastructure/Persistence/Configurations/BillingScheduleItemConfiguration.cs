// <copyright file="BillingScheduleItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BillingScheduleItem"/> to "billing_schedule_items". The items go with their plan; an invoice that is deleted
/// clears the link. The project milestone has no foreign key (the project slice owns it).
/// </summary>
public sealed class BillingScheduleItemConfiguration : IEntityTypeConfiguration<BillingScheduleItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillingScheduleItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("billing_schedule_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.BillingScheduleId).IsRequired();
        _ = builder.Property(i => i.MilestoneName).HasMaxLength(BillingScheduleItem.NameMaxLength).IsRequired();
        _ = builder.Property(i => i.MilestoneId);
        _ = builder.Property(i => i.Percentage).HasPrecision(18, 2);
        _ = builder.Property(i => i.Amount).HasPrecision(18, 2);
        _ = builder.Property(i => i.TargetDate);
        _ = builder.Property(i => i.InvoiceId);
        _ = builder.Property(i => i.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.InvoicedAt);
        _ = builder.Ignore(i => i.IsPending);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BillingSchedule>().WithMany().HasForeignKey(i => i.BillingScheduleId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(i => i.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(i => i.BillingScheduleId);
        _ = builder.HasIndex(i => new { i.TenantId, i.Status, i.TargetDate });
    }
}
