// <copyright file="TravelPerDiemRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TravelPerDiemRate"/> to the travel_per_diem_rates table.</summary>
public sealed class TravelPerDiemRateConfiguration : IEntityTypeConfiguration<TravelPerDiemRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TravelPerDiemRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("travel_per_diem_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Scope).HasMaxLength(10);
        _ = builder.Property(e => e.Country).HasMaxLength(2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.DailyAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxFreeDailyAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.LodgingDeductionPercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.BreakfastDeductionPercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.MealDeductionPercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.DeductEachMeal);
        _ = builder.Property(e => e.HalfDayMinHours);
        _ = builder.Property(e => e.FullDayMinHours);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction, e.Year, e.Scope });
    }
}
