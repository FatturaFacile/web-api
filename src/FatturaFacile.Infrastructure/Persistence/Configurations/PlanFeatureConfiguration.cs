// <copyright file="PlanFeatureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PlanFeature"/> to the Laravel table "sub_plan_features".
/// </summary>
public sealed class PlanFeatureConfiguration : IEntityTypeConfiguration<PlanFeature>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PlanFeature> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_plan_features");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(f => f.TenantId);
        _ = builder.Property(f => f.PlanId).IsRequired();
        _ = builder.Property(f => f.FeatureCode).HasMaxLength(PlanFeature.CodeMaxLength).IsRequired();
        _ = builder.Property(f => f.Name).HasMaxLength(PlanFeature.NameMaxLength).IsRequired();
        _ = builder.Property(f => f.MetricType).HasMaxLength(20).IsRequired();
        _ = builder.Property(f => f.IncludedQuantity).HasPrecision(18, 4);
        _ = builder.Property(f => f.OverageUnitPrice).HasPrecision(18, 4);
        _ = builder.Property(f => f.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(f => f.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SubscriptionPlan>().WithMany().HasForeignKey(f => f.PlanId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(f => f.PlanId);
    }
}
