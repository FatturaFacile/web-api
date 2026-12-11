// <copyright file="UsageEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UsageEvent"/> to the Laravel table "sub_usage_events".
/// </summary>
public sealed class UsageEventConfiguration : IEntityTypeConfiguration<UsageEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UsageEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_usage_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.SubscriptionId).IsRequired();
        _ = builder.Property(e => e.SubscriptionItemId).IsRequired();
        _ = builder.Property(e => e.MetricCode).HasMaxLength(UsageEvent.MetricCodeMaxLength).IsRequired();
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(UsageEvent.IdempotencyKeyMaxLength).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.EventTimestamp);
        _ = builder.Property(e => e.IsProcessed);
        _ = builder.Property(e => e.ProcessedAt);
        _ = builder.Property(e => e.Metadata);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Subscription>().WithMany().HasForeignKey(e => e.SubscriptionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SubscriptionItem>().WithMany().HasForeignKey(e => e.SubscriptionItemId).OnDelete(DeleteBehavior.NoAction);
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique();
        _ = builder.HasIndex(e => new { e.SubscriptionItemId, e.EventTimestamp });
    }
}
