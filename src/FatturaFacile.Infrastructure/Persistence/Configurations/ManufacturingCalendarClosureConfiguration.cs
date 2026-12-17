// <copyright file="ManufacturingCalendarClosureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingCalendarClosure"/>.</summary>
public sealed class ManufacturingCalendarClosureConfiguration : IEntityTypeConfiguration<ManufacturingCalendarClosure>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingCalendarClosure> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_working_calendar_closures");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CalendarId);
        _ = builder.Property(e => e.StartsOn);
        _ = builder.Property(e => e.EndsOn);
        _ = builder.Property(e => e.Reason).HasMaxLength(200);
        _ = builder.HasIndex(e => new { e.TenantId, e.CalendarId });
    }
}
