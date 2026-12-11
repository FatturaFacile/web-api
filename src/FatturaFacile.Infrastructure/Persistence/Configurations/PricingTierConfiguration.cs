// <copyright file="PricingTierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PricingTier"/> to the Laravel table "sub_pricing_tiers".
/// </summary>
public sealed class PricingTierConfiguration : IEntityTypeConfiguration<PricingTier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PricingTier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_pricing_tiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.PlanId).IsRequired();
        _ = builder.Property(t => t.TierNumber);
        _ = builder.Property(t => t.FromQuantity).HasPrecision(18, 4);
        _ = builder.Property(t => t.ToQuantity).HasPrecision(18, 4);
        _ = builder.Property(t => t.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(t => t.FlatFee).HasPrecision(18, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SubscriptionPlan>().WithMany().HasForeignKey(t => t.PlanId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => t.PlanId);
    }
}
