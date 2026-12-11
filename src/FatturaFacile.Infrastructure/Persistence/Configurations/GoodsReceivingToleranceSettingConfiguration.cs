// <copyright file="GoodsReceivingToleranceSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="GoodsReceivingToleranceSetting"/> to "goods_receiving_tolerance_settings".
/// </summary>
public sealed class GoodsReceivingToleranceSettingConfiguration : IEntityTypeConfiguration<GoodsReceivingToleranceSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodsReceivingToleranceSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("goods_receiving_tolerance_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.ScopeType).HasMaxLength(24).IsRequired();
        _ = builder.Property(s => s.ScopeId);
        _ = builder.Property(s => s.OverDeliveryTolerancePct).HasPrecision(6, 2);
        _ = builder.Property(s => s.UnderDeliveryTolerancePct).HasPrecision(6, 2);
        _ = builder.Property(s => s.EnforcementMode).HasMaxLength(32).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.ScopeType, s.ScopeId });
    }
}
