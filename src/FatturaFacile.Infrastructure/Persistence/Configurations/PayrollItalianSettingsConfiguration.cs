// <copyright file="PayrollItalianSettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollItalianSettings"/> to the payroll_italian_settings table.</summary>
public sealed class PayrollItalianSettingsConfiguration : IEntityTypeConfiguration<PayrollItalianSettings>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollItalianSettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_italian_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InpsCompanyNumber).HasMaxLength(30);
        _ = builder.Property(e => e.InpsOfficeCode).HasMaxLength(30);
        _ = builder.Property(e => e.InailCode).HasMaxLength(30);
        _ = builder.Property(e => e.EmployeeInpsRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.EmployerInpsRatePercent).HasPrecision(8, 4);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
