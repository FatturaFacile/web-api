// <copyright file="PayrollEmployeeChildConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollEmployeeChild"/> to the payroll_employee_children table.</summary>
public sealed class PayrollEmployeeChildConfiguration : IEntityTypeConfiguration<PayrollEmployeeChild>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollEmployeeChild> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_employee_children");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.FirstName).HasMaxLength(100);
        _ = builder.Property(e => e.LastName).HasMaxLength(100);
        _ = builder.Property(e => e.DateOfBirth);
        _ = builder.Property(e => e.InEducation);
        _ = builder.Property(e => e.EducationEndDate);
        _ = builder.Property(e => e.AllowanceEligible);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
