// <copyright file="WaveRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WaveRule"/> to the Laravel table "wms_wave_rules".
/// </summary>
public sealed class WaveRuleConfiguration : IEntityTypeConfiguration<WaveRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WaveRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_wave_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(WaveRule.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.MinPriority);
        _ = builder.Property(e => e.DueWithinHours);
        _ = builder.Property(e => e.ReferencePrefix).HasMaxLength(WaveRule.ReferencePrefixMaxLength);
        _ = builder.Property(e => e.MinTasks);
        _ = builder.Property(e => e.MaxTasks);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.IsActive });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
