// <copyright file="PayrollAbsenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollAbsence"/> to the payroll_absences table.</summary>
public sealed class PayrollAbsenceConfiguration : IEntityTypeConfiguration<PayrollAbsence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollAbsence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_absences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.AbsenceType).HasMaxLength(30);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.Percent).HasPrecision(5, 2);
        _ = builder.Property(e => e.Note).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.StartDate });
    }
}
