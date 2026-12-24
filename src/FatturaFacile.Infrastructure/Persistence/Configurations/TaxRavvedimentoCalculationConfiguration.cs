// <copyright file="TaxRavvedimentoCalculationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxRavvedimentoCalculation"/> to the tpc_ravvedimento_calculations table.</summary>
public sealed class TaxRavvedimentoCalculationConfiguration : IEntityTypeConfiguration<TaxRavvedimentoCalculation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxRavvedimentoCalculation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_ravvedimento_calculations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DelegationId);
        _ = builder.Property(e => e.OriginalDueDate);
        _ = builder.Property(e => e.PlannedLatePaymentDate);
        _ = builder.Property(e => e.DelayDaysCount);
        _ = builder.Property(e => e.InterestAddedToTax);
        _ = builder.Property(e => e.OriginalTaxCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Regime).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RavvedimentoTier).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.TierRuleCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PenaltyTaxCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.InterestTaxCode).HasMaxLength(12);
        _ = builder.Property(e => e.InterestBreakdown).IsRequired();
        _ = builder.Property(e => e.OriginalTaxAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReducedPenaltyPercentage).HasPrecision(8, 4);
        _ = builder.Property(e => e.CalculatedPenaltyAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CalculatedInterestAmount).HasPrecision(15, 2);
        _ = builder.HasOne<TaxF24Delegation>().WithMany().HasForeignKey(e => e.DelegationId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.DelegationId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
