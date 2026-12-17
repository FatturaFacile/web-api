// <copyright file="ManufacturingWorkingCalendarConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingWorkingCalendar"/>.</summary>
public sealed class ManufacturingWorkingCalendarConfiguration : IEntityTypeConfiguration<ManufacturingWorkingCalendar>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingWorkingCalendar> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_working_calendars");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Timezone).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.RegionCode).HasMaxLength(10);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
