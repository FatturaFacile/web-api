// <copyright file="ExpenseMileageClaimConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseMileageClaim"/> to the exm_mileage_claims table.</summary>
public sealed class ExpenseMileageClaimConfiguration : IEntityTypeConfiguration<ExpenseMileageClaim>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseMileageClaim> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_mileage_claims");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExpenseReportId);
        _ = builder.Property(e => e.ExpenseLineId);
        _ = builder.Property(e => e.OriginAddress).HasMaxLength(300);
        _ = builder.Property(e => e.DestinationAddress).HasMaxLength(300);
        _ = builder.Property(e => e.WaypointAddressesJson);
        _ = builder.Property(e => e.DistanceKm).HasPrecision(12, 2);
        _ = builder.Property(e => e.IsRoundTrip);
        _ = builder.Property(e => e.VehicleId);
        _ = builder.Property(e => e.VehicleClassCode).HasMaxLength(40);
        _ = builder.Property(e => e.VehicleMakeModel).HasMaxLength(160);
        _ = builder.Property(e => e.RatePerKm).HasPrecision(12, 4);
        _ = builder.Property(e => e.CalculatedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CalculationSource).HasMaxLength(30);
        _ = builder.Property(e => e.RateEffectiveDate);
        _ = builder.Property(e => e.RatePeriod).HasMaxLength(40);
        _ = builder.HasIndex(e => e.ExpenseReportId);
        _ = builder.HasIndex(e => e.ExpenseLineId);
    }
}
