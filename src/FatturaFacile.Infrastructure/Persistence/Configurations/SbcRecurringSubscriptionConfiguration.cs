// <copyright file="SbcRecurringSubscriptionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcRecurringSubscription"/> to "sbc_recurring_subscriptions". The tenant cascades on delete.
/// </summary>
public sealed class SbcRecurringSubscriptionConfiguration : IEntityTypeConfiguration<SbcRecurringSubscription>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcRecurringSubscription> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_recurring_subscriptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.ContractCode).HasColumnName("contract_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PlanName).HasColumnName("plan_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.BillingCycle).HasColumnName("billing_cycle").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.BaseRecurringAmount).HasColumnName("base_recurring_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.ProRataAdjustmentAmount).HasColumnName("pro_rata_adjustment_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.IndexationType).HasColumnName("indexation_type").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.LastIndexRatePct).HasColumnName("last_index_rate_pct").HasPrecision(18, 3);
        _ = builder.Property(e => e.RevaluedAmount).HasColumnName("revalued_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.MrrAmount).HasColumnName("mrr_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.ArrAmount).HasColumnName("arr_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.LifecycleStatus).HasColumnName("lifecycle_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ChurnReason).HasColumnName("churn_reason").HasMaxLength(255);
        _ = builder.Property(e => e.NextBillingDate).HasColumnName("next_billing_date");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
