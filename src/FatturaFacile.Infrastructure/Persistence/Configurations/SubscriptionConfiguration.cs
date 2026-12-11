// <copyright file="SubscriptionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Subscription"/> to the Laravel table "sub_subscriptions".
/// </summary>
public sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_subscriptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId);
        _ = builder.Property(s => s.SubscriptionNumber).HasMaxLength(Subscription.NumberMaxLength).IsRequired();
        _ = builder.Property(s => s.Name).HasMaxLength(Subscription.NameMaxLength);
        _ = builder.Property(s => s.CustomerId).IsRequired();
        _ = builder.Property(s => s.PlanId).IsRequired();
        _ = builder.Property(s => s.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.StartDate);
        _ = builder.Property(s => s.BillingAnchorDate);
        _ = builder.Property(s => s.BillingAlignment).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.CurrentPeriodStart);
        _ = builder.Property(s => s.CurrentPeriodEnd);
        _ = builder.Property(s => s.TrialEndDate);
        _ = builder.Property(s => s.TermEndDate);
        _ = builder.Property(s => s.RenewalType).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.ContractTermMonths);
        _ = builder.Property(s => s.AutoRenew);
        _ = builder.Property(s => s.CancellationNoticeDays);
        _ = builder.Property(s => s.RenewalNoticeDays);
        _ = builder.Property(s => s.RenewalPriceIncreasePercent).HasPrecision(9, 4);
        _ = builder.Property(s => s.CancelAtPeriodEnd);
        _ = builder.Property(s => s.CancellationType).HasMaxLength(30);
        _ = builder.Property(s => s.CancellationReasonCode).HasMaxLength(50);
        _ = builder.Property(s => s.CancellationReason).HasMaxLength(255);
        _ = builder.Property(s => s.CancellationEffectiveDate);
        _ = builder.Property(s => s.PausedAt);
        _ = builder.Property(s => s.ResumeOn);
        _ = builder.Property(s => s.PauseReason).HasMaxLength(255);
        _ = builder.Property(s => s.CancelledAt);
        _ = builder.Property(s => s.LastBilledAt);
        _ = builder.Property(s => s.LastIndexedAt);
        _ = builder.Property(s => s.IndexationType).HasMaxLength(20);
        _ = builder.Property(s => s.IndexationRatioPercent).HasPrecision(7, 2);
        _ = builder.Property(s => s.IndexationCapPercent).HasPrecision(7, 3);
        _ = builder.Property(s => s.IndexationBaseMonth);
        _ = builder.Property(s => s.NextIndexationDate);
        _ = builder.Property(s => s.BillingDayOfMonth);
        _ = builder.Property(s => s.PaymentTermsDays);
        _ = builder.Property(s => s.PaymentMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.BankAccountId);
        _ = builder.Property(s => s.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(s => s.Mrr).HasPrecision(18, 2);
        _ = builder.Property(s => s.Arr).HasPrecision(18, 2);
        _ = builder.Property(s => s.IsLocked);
        _ = builder.Property(s => s.Notes).HasMaxLength(Subscription.NotesMaxLength);
        _ = builder.Property(s => s.Metadata);
        _ = builder.Ignore(s => s.IsCancelled);
        _ = builder.Ignore(s => s.Anchor);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SubscriptionPlan>().WithMany().HasForeignKey(s => s.PlanId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(s => new { s.TenantId, s.SubscriptionNumber });
        _ = builder.HasIndex(s => s.PlanId);
        _ = builder.HasIndex(s => s.Status);
        _ = builder.HasIndex(s => s.CustomerId);
    }
}
