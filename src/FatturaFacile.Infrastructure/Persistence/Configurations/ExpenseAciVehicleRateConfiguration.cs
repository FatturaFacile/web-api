// <copyright file="ExpenseAciVehicleRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseAciVehicleRate"/> to the exm_aci_vehicle_rates table.</summary>
public sealed class ExpenseAciVehicleRateConfiguration : IEntityTypeConfiguration<ExpenseAciVehicleRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseAciVehicleRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_aci_vehicle_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Source).HasMaxLength(30);
        _ = builder.Property(e => e.VehicleCode).HasMaxLength(40);
        _ = builder.Property(e => e.MakeModel).HasMaxLength(160);
        _ = builder.Property(e => e.Fuel).HasMaxLength(20);
        _ = builder.Property(e => e.VehicleClass).HasMaxLength(40);
        _ = builder.Property(e => e.AnnualKmBracket);
        _ = builder.Property(e => e.RatePerKm).HasPrecision(10, 4);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.RatePeriod).HasMaxLength(40);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.HasIndex(e => new { e.Source, e.VehicleCode, e.ValidFrom });
    }
}
