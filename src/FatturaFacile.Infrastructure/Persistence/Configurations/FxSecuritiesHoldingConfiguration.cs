// <copyright file="FxSecuritiesHoldingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxSecuritiesHolding"/> to the Laravel table "fxh_securities_holdings".</summary>
public sealed class FxSecuritiesHoldingConfiguration : IEntityTypeConfiguration<FxSecuritiesHolding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxSecuritiesHolding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_securities_holdings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.CustodyBankAccountId);
        _ = builder.Property(e => e.IsinCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.SecurityName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.IssuerName).HasMaxLength(160);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AssetClass).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.QuantityNominal).HasPrecision(18, 4);
        _ = builder.Property(e => e.AveragePurchasePrice).HasPrecision(18, 6);
        _ = builder.Property(e => e.CurrentMarketPrice).HasPrecision(18, 6);
        _ = builder.Property(e => e.PriceDate);
        _ = builder.Property(e => e.AccruedCouponRateo).HasPrecision(18, 2);
        _ = builder.Property(e => e.CouponRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.CouponFrequency).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.PurchaseDate);
        _ = builder.Property(e => e.MaturityDate);
        _ = builder.Property(e => e.UnrealizedPnl).HasPrecision(18, 2);
        _ = builder.Property(e => e.RealizedPnl).HasPrecision(18, 2);
        _ = builder.Property(e => e.IncomeReceived).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsinCode });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetClass, e.Status });
    }
}
