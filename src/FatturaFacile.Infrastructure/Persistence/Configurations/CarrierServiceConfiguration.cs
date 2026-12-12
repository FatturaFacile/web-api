// <copyright file="CarrierServiceConfiguration.cs" company="Fattura Facile">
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
/// Maps <see cref="CarrierService"/> to the Laravel table "wms_carrier_services"; the rate card is a JSON column.
/// </summary>
public sealed class CarrierServiceConfiguration : IEntityTypeConfiguration<CarrierService>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CarrierService> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_carrier_services");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ShippingCarrierId).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(CarrierService.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(CarrierService.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.CutoffTime);
        _ = builder.Property(e => e.VolumetricDivisor);
        _ = builder.Property(e => e.MaxWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.TransitDays);
        _ = builder.Property(e => e.TrackingUrlTemplate).HasMaxLength(CarrierService.TrackingUrlMaxLength);
        _ = builder.Property(e => e.Currency).HasMaxLength(CarrierService.CurrencyLength).IsRequired();
        _ = builder.Property(e => e.RateCard)
            .HasConversion(
                bands => RateCardText(bands),
                text => ReadRateCard(text),
                new ValueComparer<IReadOnlyList<CarrierRateBand>>(
                    (left, right) => string.Equals(RateCardText(left!), RateCardText(right!), StringComparison.Ordinal),
                    bands => StringComparer.Ordinal.GetHashCode(RateCardText(bands)),
                    bands => bands.ToList()));
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ShippingCarrier>().WithMany().HasForeignKey(e => e.ShippingCarrierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => e.CompanyId);
    }

    private static string RateCardText(IReadOnlyList<CarrierRateBand> bands) => JsonSerializer.Serialize(bands);

    private static IReadOnlyList<CarrierRateBand> ReadRateCard(string? text) =>
        string.IsNullOrWhiteSpace(text) ? [] : JsonSerializer.Deserialize<List<CarrierRateBand>>(text) ?? [];
}
