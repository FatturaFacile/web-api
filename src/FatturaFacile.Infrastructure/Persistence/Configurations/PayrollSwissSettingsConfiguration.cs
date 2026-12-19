// <copyright file="PayrollSwissSettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollSwissSettings"/> to the payroll_swiss_settings table.</summary>
public sealed class PayrollSwissSettingsConfiguration : IEntityTypeConfiguration<PayrollSwissSettings>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollSwissSettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_swiss_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AhvEmployeeRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.AhvEmployerRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.AhvAdministrationCostPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.AlvEmployeeRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.AlvEmployerRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.AlvAnnualCeiling).HasPrecision(18, 2);
        _ = builder.Property(e => e.UvgAnnualCeiling).HasPrecision(18, 2);
        _ = builder.Property(e => e.NbuEmployeeRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.BuEmployerRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.KtgEmployeeRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.KtgEmployerRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.FakEmployerRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.BvgEmployerSharePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.BvgRiskRatePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.PensionerAllowanceMonthly).HasPrecision(18, 2);
        _ = builder.Property(e => e.DefaultCanton).HasMaxLength(2);
        _ = builder.Property(e => e.AhvMemberNumber).HasMaxLength(50);
        _ = builder.Property(e => e.UvgInsurer).HasMaxLength(255);
        _ = builder.Property(e => e.BvgInsurer).HasMaxLength(255);
        _ = builder.Property(e => e.WithholdingDebtorNumbers);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
