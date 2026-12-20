// <copyright file="ItalianPayrollPeriodConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItalianPayrollPeriod"/> to the ipp_payroll_periods table.</summary>
public sealed class ItalianPayrollPeriodConfiguration : IEntityTypeConfiguration<ItalianPayrollPeriod>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianPayrollPeriod> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ipp_payroll_periods");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LegalEntityId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.IncludeTredicesima);
        _ = builder.Property(e => e.IncludeQuattordicesima);
        _ = builder.Property(e => e.Status).HasMaxLength(30);
        _ = builder.Property(e => e.ExportFormat).HasMaxLength(30);
        _ = builder.Property(e => e.ExportChecksum).HasMaxLength(64);
        _ = builder.Property(e => e.ValidatedAt);
        _ = builder.Property(e => e.ValidatedBy);
        _ = builder.Property(e => e.ExportedAt);
        _ = builder.Property(e => e.ExportedBy);
        _ = builder.Property(e => e.PaidAt);
        _ = builder.Property(e => e.ValidationReportJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.LegalEntityId, e.Year, e.Month });
    }
}
