// <copyright file="AssetBookConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetBook"/> to the Laravel table "eam_asset_books".</summary>
public sealed class AssetBookConfiguration : IEntityTypeConfiguration<AssetBook>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetBook> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_books");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.LedgerType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DepreciationMethod).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.UsefulLifeMonths);
        _ = builder.Property(e => e.RatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.DecliningBalanceFactor).HasPrecision(6, 4);
        _ = builder.Property(e => e.ProRataConvention).HasMaxLength(20);
        _ = builder.Property(e => e.DepreciationStartDate);
        _ = builder.Property(e => e.Cost).HasPrecision(15, 2);
        _ = builder.Property(e => e.SalvageValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.DepreciableBase).HasPrecision(15, 2);
        _ = builder.Property(e => e.AccumulatedDepreciation).HasPrecision(15, 2);
        _ = builder.Property(e => e.NetBookValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalExpectedUnits).HasPrecision(15, 2);
        _ = builder.Property(e => e.ConsumedUnits).HasPrecision(15, 2);
        _ = builder.Property(e => e.LastPeriodCode).HasMaxLength(20);
        _ = builder.Property(e => e.IsFullyDepreciated);
        _ = builder.Property(e => e.PostsToGl);
        _ = builder.Property(e => e.FiscalRegime).HasMaxLength(40);
        _ = builder.Property(e => e.FiscalRateId);
        _ = builder.Property(e => e.SwitchToStraightLine);
        _ = builder.Property(e => e.ImmediateExpensing);
        _ = builder.Property(e => e.FirstYearHalfRate);
        _ = builder.Property(e => e.ProMemoriaValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.ImpairmentLossTotal).HasPrecision(15, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.LedgerType }).IsUnique();
    }
}
