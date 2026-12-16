// <copyright file="FxCashPoolConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxCashPool"/> to the Laravel table "fxh_cash_pools".</summary>
public sealed class FxCashPoolConfiguration : IEntityTypeConfiguration<FxCashPool>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxCashPool> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_cash_pools");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GroupHoldingCompanyId);
        _ = builder.Property(e => e.PoolCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.PoolName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.HeaderMasterAccountId);
        _ = builder.Property(e => e.PoolingType).HasMaxLength(28).IsRequired();
        _ = builder.Property(e => e.TargetBalanceAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.LendingRateRule).IsRequired();
        _ = builder.Property(e => e.BorrowingRateRule).IsRequired();
        _ = builder.Property(e => e.DayCountConvention).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.QuarterLiquidationSchedule);
        _ = builder.Property(e => e.SafeHarbourEnforcement).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PoolCode }).IsUnique();
    }
}
