// <copyright file="InvoiceScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InvoiceSchedule"/> to the Laravel table "sub_invoice_schedules".
/// </summary>
public sealed class InvoiceScheduleConfiguration : IEntityTypeConfiguration<InvoiceSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_invoice_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId);
        _ = builder.Property(s => s.SubscriptionId).IsRequired();
        _ = builder.Property(s => s.BillingKind).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.BillingRunId);
        _ = builder.Property(s => s.ScheduledBillingDate);
        _ = builder.Property(s => s.ServicePeriodStart);
        _ = builder.Property(s => s.ServicePeriodEnd);
        _ = builder.Property(s => s.EstimatedAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.InvoiceId);
        _ = builder.Property(s => s.CreditNoteId);
        _ = builder.Property(s => s.Error).HasMaxLength(InvoiceSchedule.ErrorMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Subscription>().WithMany().HasForeignKey(s => s.SubscriptionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.SubscriptionId, s.BillingKind, s.ServicePeriodStart });
        _ = builder.HasIndex(s => s.InvoiceId);
        _ = builder.HasIndex(s => s.Status);
    }
}
