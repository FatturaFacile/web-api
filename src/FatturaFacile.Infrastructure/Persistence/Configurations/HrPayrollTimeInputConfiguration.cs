// <copyright file="HrPayrollTimeInputConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollTimeInput"/> to the hr_payroll_time_inputs table.</summary>
public sealed class HrPayrollTimeInputConfiguration : IEntityTypeConfiguration<PayrollTimeInput>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollTimeInput> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_payroll_time_inputs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.WageTypeCode).HasMaxLength(6).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.Rate).HasPrecision(18, 4);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Note);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.Year, e.Month, e.WageTypeCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.Month });
    }
}
