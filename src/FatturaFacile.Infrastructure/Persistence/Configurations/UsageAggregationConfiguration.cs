// <copyright file="UsageAggregationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UsageAggregation"/> to the Laravel table "sub_usage_aggregations".
/// </summary>
public sealed class UsageAggregationConfiguration : IEntityTypeConfiguration<UsageAggregation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UsageAggregation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_usage_aggregations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SubscriptionItemId).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.TotalConsumed).HasPrecision(18, 4);
        _ = builder.Property(e => e.IncludedAllowance).HasPrecision(18, 4);
        _ = builder.Property(e => e.BillableOverage).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.BillableAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsBilled);
        _ = builder.Property(e => e.BilledAt);
        _ = builder.Property(e => e.InvoiceScheduleId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SubscriptionItem>().WithMany().HasForeignKey(e => e.SubscriptionItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.SubscriptionItemId, e.PeriodStart, e.PeriodEnd });
    }
}
