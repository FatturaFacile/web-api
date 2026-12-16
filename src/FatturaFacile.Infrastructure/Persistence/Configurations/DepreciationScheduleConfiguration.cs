// <copyright file="DepreciationScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DepreciationSchedule"/> to the Laravel table "eam_depreciation_schedules".</summary>
public sealed class DepreciationScheduleConfiguration : IEntityTypeConfiguration<DepreciationSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DepreciationSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_depreciation_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.LedgerType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PeriodCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PeriodType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DepreciationMethod).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.OpeningBookValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.DepreciationAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ClosingBookValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.AccumulatedDepreciation).HasPrecision(15, 2);
        _ = builder.Property(e => e.UnitsProduced).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.CalculatedAt);
        _ = builder.Property(e => e.PostedAt);
        _ = builder.Property(e => e.CalculationSnapshotJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DepreciationRun>().WithMany().HasForeignKey(e => e.RunId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.LedgerType, e.PeriodCode });
        _ = builder.HasIndex(e => e.RunId);
    }
}
