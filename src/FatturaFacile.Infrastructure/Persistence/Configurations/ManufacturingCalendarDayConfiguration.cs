// <copyright file="ManufacturingCalendarDayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingCalendarDay"/>.</summary>
public sealed class ManufacturingCalendarDayConfiguration : IEntityTypeConfiguration<ManufacturingCalendarDay>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingCalendarDay> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_calendar_exceptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.CalendarDate);
        _ = builder.Property(e => e.AvailableHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.Reason).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterId, e.CalendarDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
