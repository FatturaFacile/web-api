// <copyright file="WmsWaveConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WmsWave"/> to the Laravel table "wms_waves".
/// </summary>
public sealed class WmsWaveConfiguration : IEntityTypeConfiguration<WmsWave>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WmsWave> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_waves");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.WaveRuleId);
        _ = builder.Property(e => e.Number).HasMaxLength(WmsWave.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.TaskCount);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WaveRule>().WithMany().HasForeignKey(e => e.WaveRuleId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.Number);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Number }).IsUnique();

        // A null company never collides in a unique index, so the numbers of rows without company need their own index.
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("company_id IS NULL");
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
