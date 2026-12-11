// <copyright file="SubscriptionPlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SubscriptionPlan"/> to the Laravel table "sub_plans".
/// </summary>
public sealed class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.CompanyId);
        _ = builder.Property(p => p.PlanCode).HasMaxLength(SubscriptionPlan.CodeMaxLength).IsRequired();
        _ = builder.Property(p => p.Name).HasMaxLength(SubscriptionPlan.NameMaxLength).IsRequired();
        _ = builder.Property(p => p.Description).HasMaxLength(SubscriptionPlan.DescriptionMaxLength);
        _ = builder.Property(p => p.BillingInterval).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.IntervalCount);
        _ = builder.Property(p => p.BillingAlignment).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.PricingModel).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.Currency).HasMaxLength(SubscriptionPlan.CurrencyLength).IsRequired();
        _ = builder.Property(p => p.SetupFee).HasPrecision(18, 2);
        _ = builder.Property(p => p.BasePrice).HasPrecision(18, 4);
        _ = builder.Property(p => p.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(p => p.TrialPeriodDays);
        _ = builder.Property(p => p.MinCommitmentCycles);
        _ = builder.Property(p => p.RenewalPriceIncreasePercent).HasPrecision(9, 4);
        _ = builder.Property(p => p.RevenueAccountId);
        _ = builder.Property(p => p.DeferredRevenueAccountId);
        _ = builder.Property(p => p.IsActive);
        _ = builder.Property(p => p.Translations);
        _ = builder.Property(p => p.Metadata);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.PlanCode });
        _ = builder.HasIndex(p => p.CompanyId);
    }
}
