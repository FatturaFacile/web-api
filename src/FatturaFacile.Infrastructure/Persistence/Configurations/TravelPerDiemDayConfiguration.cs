// <copyright file="TravelPerDiemDayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TravelPerDiemDay"/> to the travel_per_diem_days table.</summary>
public sealed class TravelPerDiemDayConfiguration : IEntityTypeConfiguration<TravelPerDiemDay>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TravelPerDiemDay> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("travel_per_diem_days");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.TripId);
        _ = builder.Property(e => e.RateId);
        _ = builder.Property(e => e.Day);
        _ = builder.Property(e => e.HoursAway).HasPrecision(5, 2);
        _ = builder.Property(e => e.DayFactor).HasPrecision(4, 2);
        _ = builder.Property(e => e.BreakfastProvided);
        _ = builder.Property(e => e.LunchProvided);
        _ = builder.Property(e => e.DinnerProvided);
        _ = builder.Property(e => e.LodgingProvided);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DeductionAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxFreeAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxableAmount).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.TripId });
    }
}
