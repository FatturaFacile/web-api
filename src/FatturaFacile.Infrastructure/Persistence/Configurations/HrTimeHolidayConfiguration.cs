// <copyright file="HrTimeHolidayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TimeHoliday"/>.</summary>
public sealed class HrTimeHolidayConfiguration : IEntityTypeConfiguration<TimeHoliday>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TimeHoliday> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_public_holidays");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Canton).HasMaxLength(2);
        _ = builder.Property(e => e.HolidayDate);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.DayFraction).HasPrecision(3, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.HolidayDate });
    }
}
