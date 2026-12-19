// <copyright file="PayrollFrontierWorkLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollFrontierWorkLog"/> to the payroll_frontier_work_logs table.</summary>
public sealed class PayrollFrontierWorkLogConfiguration : IEntityTypeConfiguration<PayrollFrontierWorkLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollFrontierWorkLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_frontier_work_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.Location).HasMaxLength(30);
        _ = builder.Property(e => e.DayFraction).HasPrecision(3, 2);
        _ = builder.Property(e => e.Source).HasMaxLength(20);
        _ = builder.Property(e => e.Note).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.WorkDate }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkDate });
    }
}
