// <copyright file="SlottingRecommendationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SlottingRecommendation"/> to the Laravel table "wms_slotting_recommendations".
/// </summary>
public sealed class SlottingRecommendationConfiguration : IEntityTypeConfiguration<SlottingRecommendation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SlottingRecommendation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_slotting_recommendations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.SlottingRuleId);
        _ = builder.Property(e => e.AbcClass).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Velocity).HasPrecision(14, 4);
        _ = builder.Property(e => e.PeriodDays);
        _ = builder.Property(e => e.FromBinId);
        _ = builder.Property(e => e.ToBinId).IsRequired();
        _ = builder.Property(e => e.TargetBinType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.TaskId);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.Reason).HasMaxLength(SlottingRecommendation.ReasonMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(e => e.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SlottingRule>().WithMany().HasForeignKey(e => e.SlottingRuleId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(e => e.FromBinId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(e => e.ToBinId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WmsTask>().WithMany().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
