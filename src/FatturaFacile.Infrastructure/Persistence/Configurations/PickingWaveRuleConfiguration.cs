// <copyright file="PickingWaveRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingWaveRule"/> to the Laravel table "picking_wave_rules"; the carrier, country and postal code lists are JSON columns.
/// </summary>
public sealed class PickingWaveRuleConfiguration : IEntityTypeConfiguration<PickingWaveRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PickingWaveRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("picking_wave_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(PickingWaveRule.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(PickingWaveRule.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.CarrierIds)
            .HasConversion(
                ids => JsonSerializer.Serialize(ids, (JsonSerializerOptions?)null),
                text => ReadList<Guid>(text),
                ListComparer<Guid>());
        _ = builder.Property(e => e.CutoffTime);
        _ = builder.Property(e => e.DeliveryPriority).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ShippingZone).HasMaxLength(PickingWaveRule.ShippingZoneMaxLength);
        _ = builder.Property(e => e.CountryCodes)
            .HasConversion(
                codes => JsonSerializer.Serialize(codes, (JsonSerializerOptions?)null),
                text => ReadList<string>(text),
                ListComparer<string>());
        _ = builder.Property(e => e.PostalCodePrefixes)
            .HasConversion(
                prefixes => JsonSerializer.Serialize(prefixes, (JsonSerializerOptions?)null),
                text => ReadList<string>(text),
                ListComparer<string>());
        _ = builder.Property(e => e.SingleLineOnly);
        _ = builder.Property(e => e.MaxOrdersPerWave);
        _ = builder.Property(e => e.MaxLinesPerWave);
        _ = builder.Property(e => e.MaxTotalWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.DefaultPickingStrategy).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AutoRelease);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.IsActive });
        _ = builder.HasIndex(e => e.CompanyId);
    }

    private static ValueComparer<IReadOnlyList<T>> ListComparer<T>() =>
        new(
            (left, right) => left!.SequenceEqual(right!),
            list => list.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
            list => list.ToList());

    private static IReadOnlyList<T> ReadList<T>(string? text) =>
        string.IsNullOrWhiteSpace(text) ? [] : JsonSerializer.Deserialize<List<T>>(text) ?? [];
}
