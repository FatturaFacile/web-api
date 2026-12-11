// <copyright file="SubscriptionItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SubscriptionItem"/> to the Laravel table "sub_subscription_items".
/// </summary>
public sealed class SubscriptionItemConfiguration : IEntityTypeConfiguration<SubscriptionItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SubscriptionItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_subscription_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.SubscriptionId).IsRequired();
        _ = builder.Property(i => i.PlanId);
        _ = builder.Property(i => i.ItemType).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.Description).HasMaxLength(SubscriptionItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.DiscountPercentage).HasPrecision(7, 2);
        _ = builder.Property(i => i.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(i => i.PriceFactor).HasPrecision(18, 8);
        _ = builder.Property(i => i.SubtotalRecurring).HasPrecision(18, 2);
        _ = builder.Property(i => i.MetricId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Subscription>().WithMany().HasForeignKey(i => i.SubscriptionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.SubscriptionId);
    }
}
