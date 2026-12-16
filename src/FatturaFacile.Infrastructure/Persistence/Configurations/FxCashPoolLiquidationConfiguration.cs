// <copyright file="FxCashPoolLiquidationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxCashPoolLiquidation"/> to the Laravel table "fxh_cash_pool_liquidations".</summary>
public sealed class FxCashPoolLiquidationConfiguration : IEntityTypeConfiguration<FxCashPoolLiquidation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxCashPoolLiquidation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_cash_pool_liquidations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PoolId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.Quarter);
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.TotalCreditInterest).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalDebitInterest).HasPrecision(18, 2);
        _ = builder.Property(e => e.SafeHarbourBreaches);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.PostedAt);
        _ = builder.HasOne<FxCashPool>().WithMany().HasForeignKey(e => e.PoolId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PoolId, e.FiscalYear, e.Quarter });
    }
}
