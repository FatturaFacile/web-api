// <copyright file="WorkflowBusinessCalendarConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowBusinessCalendar"/>.</summary>
public sealed class WorkflowBusinessCalendarConfiguration : IEntityTypeConfiguration<WorkflowBusinessCalendar>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowBusinessCalendar> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_business_calendars");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Timezone).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.WorkMonday);
        _ = builder.Property(e => e.WorkTuesday);
        _ = builder.Property(e => e.WorkWednesday);
        _ = builder.Property(e => e.WorkThursday);
        _ = builder.Property(e => e.WorkFriday);
        _ = builder.Property(e => e.WorkSaturday);
        _ = builder.Property(e => e.WorkSunday);
        _ = builder.Property(e => e.WorkHoursStart);
        _ = builder.Property(e => e.WorkHoursEnd);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsDefault });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
