// <copyright file="PayrollWorkCalendarMonthConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollWorkCalendarMonth"/> to the payroll_work_calendars table.</summary>
public sealed class PayrollWorkCalendarMonthConfiguration : IEntityTypeConfiguration<PayrollWorkCalendarMonth>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollWorkCalendarMonth> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_work_calendars");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgreementCode).HasMaxLength(30);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.PlannedHours).HasPrecision(6, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementCode, e.Year, e.Month });
    }
}
