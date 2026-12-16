// <copyright file="DriverValueConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DriverValue"/> to the Laravel table "analytical_driver_values".</summary>
public sealed class DriverValueConfiguration : IEntityTypeConfiguration<DriverValue>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DriverValue> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_driver_values");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AllocationDriverId);
        _ = builder.Property(e => e.AnalyticalCenterId);
        _ = builder.Property(e => e.PeriodKey).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.Value).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.AllocationDriverId, e.AnalyticalCenterId, e.PeriodKey }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodKey });
    }
}
