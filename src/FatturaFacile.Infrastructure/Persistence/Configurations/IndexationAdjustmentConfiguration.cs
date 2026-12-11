// <copyright file="IndexationAdjustmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IndexationAdjustment"/> to the Laravel table "sub_indexation_adjustments".
/// </summary>
public sealed class IndexationAdjustmentConfiguration : IEntityTypeConfiguration<IndexationAdjustment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IndexationAdjustment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_indexation_adjustments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.CompanyId);
        _ = builder.Property(a => a.SubscriptionId).IsRequired();
        _ = builder.Property(a => a.IndexType).HasMaxLength(20).IsRequired();
        _ = builder.Property(a => a.BaseMonth);
        _ = builder.Property(a => a.ReferenceMonth);
        _ = builder.Property(a => a.BaseIndex).HasPrecision(18, 4);
        _ = builder.Property(a => a.NewIndex).HasPrecision(18, 4);
        _ = builder.Property(a => a.VariationPercent).HasPrecision(18, 4);
        _ = builder.Property(a => a.AppliedPercent).HasPrecision(18, 4);
        _ = builder.Property(a => a.OldRecurringAmount).HasPrecision(18, 2);
        _ = builder.Property(a => a.NewRecurringAmount).HasPrecision(18, 2);
        _ = builder.Property(a => a.OldMrr).HasPrecision(18, 2);
        _ = builder.Property(a => a.NewMrr).HasPrecision(18, 2);
        _ = builder.Property(a => a.EffectiveDate);
        _ = builder.Property(a => a.NotifiedAt);
        _ = builder.Property(a => a.CalculationSheet).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Subscription>().WithMany().HasForeignKey(a => a.SubscriptionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.SubscriptionId, a.EffectiveDate, a.IndexType }).IsUnique();
    }
}
