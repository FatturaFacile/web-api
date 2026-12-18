// <copyright file="LmHolidayCalendarConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmHolidayCalendar"/> to the lm_holiday_calendars table.</summary>
public sealed class LmHolidayCalendarConfiguration : IEntityTypeConfiguration<LmHolidayCalendar>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmHolidayCalendar> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_holiday_calendars");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.CantonOrProvinceCode).HasMaxLength(20);
        _ = builder.Property(e => e.MunicipalityName).HasMaxLength(120);
        _ = builder.Property(e => e.MunicipalityPatronSaintDate).HasMaxLength(5);
        _ = builder.Property(e => e.MunicipalityPatronSaintName).HasMaxLength(120);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.SundayHolidayRule).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.HolidaysJson);
        _ = builder.Property(e => e.WorkingDaysJson);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code, e.Year }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Country, e.Year });
    }
}
