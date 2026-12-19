// <copyright file="PayrollEmployeeProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollEmployeeProfile"/> to the payroll_employee_profiles table.</summary>
public sealed class PayrollEmployeeProfileConfiguration : IEntityTypeConfiguration<PayrollEmployeeProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollEmployeeProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_employee_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.ResidenceCountry).HasMaxLength(2);
        _ = builder.Property(e => e.WorkCanton).HasMaxLength(2);
        _ = builder.Property(e => e.WithholdingTaxCode).HasMaxLength(20);
        _ = builder.Property(e => e.HourlyWage).HasPrecision(12, 4);
        _ = builder.Property(e => e.SwissPermitType).HasMaxLength(10);
        _ = builder.Property(e => e.SwissPermitValidUntil);
        _ = builder.Property(e => e.FrontierRegime).HasMaxLength(20);
        _ = builder.Property(e => e.FrontierStatusValidFrom);
        _ = builder.Property(e => e.FrontierContinuousSince);
        _ = builder.Property(e => e.FrontierEmploymentInterrupted);
        _ = builder.Property(e => e.FrontierMunicipalityIstat).HasMaxLength(6);
        _ = builder.Property(e => e.FrontierCommuneInZone);
        _ = builder.Property(e => e.FrontierReturnsDaily);
        _ = builder.Property(e => e.FrontierApply80PercentBasis);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId }).IsUnique();
    }
}
