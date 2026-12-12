// <copyright file="SlottingRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SlottingRule"/> to the Laravel table "wms_slotting_rules".
/// </summary>
public sealed class SlottingRuleConfiguration : IEntityTypeConfiguration<SlottingRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SlottingRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_slotting_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(SlottingRule.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.AbcClass).HasMaxLength(30);
        _ = builder.Property(e => e.MinVelocity).HasPrecision(14, 4);
        _ = builder.Property(e => e.MaxVelocity).HasPrecision(14, 4);
        _ = builder.Property(e => e.TargetBinType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.TargetZoneId);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseZone>().WithMany().HasForeignKey(e => e.TargetZoneId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.IsActive });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
