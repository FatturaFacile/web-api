// <copyright file="TravelMileageRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TravelMileageRate"/> to the travel_mileage_rates table.</summary>
public sealed class TravelMileageRateConfiguration : IEntityTypeConfiguration<TravelMileageRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TravelMileageRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("travel_mileage_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.VehicleType).HasMaxLength(20);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.RatePerKm).HasPrecision(10, 4);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction, e.Year, e.VehicleType });
    }
}
