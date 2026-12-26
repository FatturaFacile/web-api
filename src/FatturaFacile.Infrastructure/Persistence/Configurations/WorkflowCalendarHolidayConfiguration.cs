// <copyright file="WorkflowCalendarHolidayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowCalendarHoliday"/>.</summary>
public sealed class WorkflowCalendarHolidayConfiguration : IEntityTypeConfiguration<WorkflowCalendarHoliday>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowCalendarHoliday> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_calendar_holidays");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CalendarId);
        _ = builder.Property(e => e.HolidayDate);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.HolidayType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Region).HasMaxLength(10);

        // A removed day stays as a deleted row and can be added again.
        _ = builder.HasIndex(e => new { e.CalendarId, e.HolidayDate }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<WorkflowBusinessCalendar>().WithMany().HasForeignKey(e => e.CalendarId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
