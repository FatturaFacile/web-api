// <copyright file="RpLocalHolidayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResourceCapacity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RpLocalHoliday"/> to the rp_local_holidays table.</summary>
public sealed class RpLocalHolidayConfiguration : IEntityTypeConfiguration<RpLocalHoliday>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RpLocalHoliday> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rp_local_holidays");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.RegionCode).HasMaxLength(10);
        _ = builder.Property(e => e.Municipality).HasMaxLength(120);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.Day);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.DayFraction).HasPrecision(3, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Country });
    }
}
