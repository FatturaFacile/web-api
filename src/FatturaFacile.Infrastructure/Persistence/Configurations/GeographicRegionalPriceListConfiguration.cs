// <copyright file="GeographicRegionalPriceListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GeographicRegionalPriceList"/> to "geographic_regional_price_lists".</summary>
public sealed class GeographicRegionalPriceListConfiguration : IEntityTypeConfiguration<GeographicRegionalPriceList>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GeographicRegionalPriceList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("geographic_regional_price_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(l => l.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(l => l.BasePriceListId);
        _ = builder.Property(l => l.Zones)
            .HasColumnName("region_canton_or_branch_list")
            .HasConversion(
                value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<GeoZones>(json, JsonSerializerOptions.Default) ?? GeoZones.Everywhere,
                new ValueComparer<GeoZones>(
                    (left, right) => JsonSerializer.Serialize(left, JsonSerializerOptions.Default) == JsonSerializer.Serialize(right, JsonSerializerOptions.Default),
                    value => StringComparer.Ordinal.GetHashCode(JsonSerializer.Serialize(value, JsonSerializerOptions.Default)),
                    value => value));
        _ = builder.Property(l => l.RegionalMarkupOrDiscountPct).HasPrecision(7, 2);
        _ = builder.Property(l => l.TransportZoneSurchargeType).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.TransportZoneSurchargeValue).HasPrecision(14, 4);
        _ = builder.Property(l => l.TransportZoneWeightTiers).HasJsonListConversion();
        _ = builder.Property(l => l.Priority);
        _ = builder.Property(l => l.ValidFrom);
        _ = builder.Property(l => l.ValidTo);
        _ = builder.Property(l => l.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(l => new { l.TenantId, l.IsActive, l.Priority });
    }
}
