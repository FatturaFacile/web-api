// <copyright file="HrShiftConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Shift"/> to the hr_shifts table.</summary>
public sealed class HrShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_shifts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.ShiftTypeId);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.StartsAt);
        _ = builder.Property(e => e.EndsAt);
        _ = builder.Property(e => e.BreakMinutes);
        _ = builder.Property(e => e.PlannedMinutes);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ShiftPublicationId);
        _ = builder.Property(e => e.Note);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkDate, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.WorkDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.WorkDate, e.ShiftTypeId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
