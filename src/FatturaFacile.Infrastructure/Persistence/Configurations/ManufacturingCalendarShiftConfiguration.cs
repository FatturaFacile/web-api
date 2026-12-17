// <copyright file="ManufacturingCalendarShiftConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingCalendarShift"/>.</summary>
public sealed class ManufacturingCalendarShiftConfiguration : IEntityTypeConfiguration<ManufacturingCalendarShift>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingCalendarShift> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_working_calendar_shifts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CalendarId);
        _ = builder.Property(e => e.DayOfWeek);
        _ = builder.Property(e => e.ShiftCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StartTime);
        _ = builder.Property(e => e.EndTime);
        _ = builder.Property(e => e.BreakMinutes);
        _ = builder.Property(e => e.LaborMultiplier).HasPrecision(6, 4);
        _ = builder.Ignore(e => e.CrossesMidnight);
        _ = builder.Ignore(e => e.NetAvailableMinutes);
        _ = builder.HasIndex(e => new { e.TenantId, e.CalendarId });
    }
}
