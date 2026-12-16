// <copyright file="FxValuationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxValuation"/> to the Laravel table "fxh_valuations".</summary>
public sealed class FxValuationConfiguration : IEntityTypeConfiguration<FxValuation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxValuation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_valuations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContractId);
        _ = builder.Property(e => e.ValuationDate);
        _ = builder.Property(e => e.SpotRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.ForwardRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.DiscountFactor).HasPrecision(12, 8);
        _ = builder.Property(e => e.FairValueSellCurrency).HasPrecision(18, 2);
        _ = builder.Property(e => e.FairValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.CarryingAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.HypotheticalFairValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.EffectivePortion).HasPrecision(18, 2);
        _ = builder.Property(e => e.IneffectivePortion).HasPrecision(18, 2);
        _ = builder.Property(e => e.OffsetRatio).HasPrecision(10, 2);
        _ = builder.Property(e => e.WithinCorridor);
        _ = builder.Property(e => e.MarketObservable);
        _ = builder.Property(e => e.HierarchyLevel).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ReportingCurrency).HasMaxLength(3).IsRequired();
        _ = builder.HasOne<FxDerivativeContract>().WithMany().HasForeignKey(e => e.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContractId, e.ValuationDate });
    }
}
