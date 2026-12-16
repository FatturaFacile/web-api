// <copyright file="FxDerivativeContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxDerivativeContract"/> to the Laravel table "fxh_derivative_contracts".</summary>
public sealed class FxDerivativeContractConfiguration : IEntityTypeConfiguration<FxDerivativeContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxDerivativeContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_derivative_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ContractCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.BankCounterpartyId);
        _ = builder.Property(e => e.BankCounterpartyName).HasMaxLength(160);
        _ = builder.Property(e => e.InstrumentType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.HedgePurpose).HasMaxLength(28).IsRequired();
        _ = builder.Property(e => e.BuyCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.SellCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.NotionalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ForwardStrikeRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.SpotRateAtInception).HasPrecision(18, 8);
        _ = builder.Property(e => e.SwapPoints).HasPrecision(18, 8);
        _ = builder.Property(e => e.OptionCapRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.OptionFloorRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.TradeDate);
        _ = builder.Property(e => e.ValueDate);
        _ = builder.Property(e => e.MaturityDate);
        _ = builder.Property(e => e.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ReportingCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.HedgedItemDescription).HasMaxLength(255);
        _ = builder.Property(e => e.HedgeDocumentation);
        _ = builder.Property(e => e.AllocatedNotional).HasPrecision(18, 2);
        _ = builder.Property(e => e.SettledNotional).HasPrecision(18, 2);
        _ = builder.Property(e => e.MarkToMarketFairValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.CarryingAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.LastMtmValuationDate);
        _ = builder.Property(e => e.EffectivePortionMtm).HasPrecision(18, 2);
        _ = builder.Property(e => e.IneffectivePortionMtm).HasPrecision(18, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContractCode }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.MaturityDate });
    }
}
