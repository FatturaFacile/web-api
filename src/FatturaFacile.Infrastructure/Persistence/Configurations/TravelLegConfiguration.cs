// <copyright file="TravelLegConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TravelLeg"/> to the travel_legs table.</summary>
public sealed class TravelLegConfiguration : IEntityTypeConfiguration<TravelLeg>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TravelLeg> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("travel_legs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.TripId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.LegType).HasMaxLength(20);
        _ = builder.Property(e => e.FromLocation).HasMaxLength(150);
        _ = builder.Property(e => e.ToLocation).HasMaxLength(150);
        _ = builder.Property(e => e.DepartsAt);
        _ = builder.Property(e => e.ArrivesAt);
        _ = builder.Property(e => e.Provider).HasMaxLength(150);
        _ = builder.Property(e => e.BookingReference).HasMaxLength(60);
        _ = builder.Property(e => e.BookingStatus).HasMaxLength(20);
        _ = builder.Property(e => e.BookedCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.TripId });
    }
}
