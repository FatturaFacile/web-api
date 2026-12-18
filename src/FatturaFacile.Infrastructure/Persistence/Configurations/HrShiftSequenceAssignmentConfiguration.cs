// <copyright file="HrShiftSequenceAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ShiftSequenceAssignment"/> to the hr_shift_sequence_assignments table.</summary>
public sealed class HrShiftSequenceAssignmentConfiguration : IEntityTypeConfiguration<ShiftSequenceAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ShiftSequenceAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_shift_sequence_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.ShiftSequenceId);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.OffsetDays);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.StartDate });
        _ = builder.HasIndex(e => e.ShiftSequenceId);
    }
}
