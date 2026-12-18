// <copyright file="HrShiftExceptionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ShiftException"/> to the hr_shift_exceptions table.</summary>
public sealed class HrShiftExceptionConfiguration : IEntityTypeConfiguration<ShiftException>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ShiftException> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_shift_exceptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExceptionDate);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.ShiftTypeId);
        _ = builder.Property(e => e.Reason).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.ExceptionDate });
    }
}
