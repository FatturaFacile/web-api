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
        _ = builder.Property(e => e.SocialSecurityNumber).HasMaxLength(30);
        _ = builder.Property(e => e.Iban).HasMaxLength(34);
        _ = builder.Property(e => e.QrIban).HasMaxLength(34);
        _ = builder.Property(e => e.Street).HasMaxLength(255);
        _ = builder.Property(e => e.HouseNumber).HasMaxLength(20);
        _ = builder.Property(e => e.PostalCode).HasMaxLength(20);
        _ = builder.Property(e => e.City).HasMaxLength(255);
        _ = builder.Property(e => e.Gender).HasMaxLength(1);
        _ = builder.Property(e => e.ResidencePermit).HasMaxLength(10);
        _ = builder.Property(e => e.ResidenceCanton).HasMaxLength(2);
        _ = builder.Property(e => e.CivilStatus).HasMaxLength(30);
        _ = builder.Property(e => e.PayType).HasMaxLength(10);
        _ = builder.Property(e => e.WeeklyHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.WithholdingTaxRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.NonOccupationalAccidentRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.OccupationalAccidentRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.DailySicknessRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.FamilyAllowanceFundRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.PensionFundEmployeeRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.RegionalSurchargeRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.MunicipalSurchargeRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.CollectiveAgreementCode).HasMaxLength(30);
        _ = builder.Property(e => e.ContractLevel).HasMaxLength(30);
        _ = builder.Property(e => e.InpsQualification).HasMaxLength(30);
        _ = builder.Property(e => e.RegionCode).HasMaxLength(10);
        _ = builder.Property(e => e.MunicipalityCode).HasMaxLength(10);
        _ = builder.Property(e => e.BirthPlace).HasMaxLength(255);
        _ = builder.Property(e => e.BirthDate);
        _ = builder.Property(e => e.ItalianTaxCode).HasMaxLength(16);
        _ = builder.Property(e => e.CclZone).HasMaxLength(30);
        _ = builder.Property(e => e.OtherEmploymentFtePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.QstRateDeterminingPercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.SwissPermitNumber).HasMaxLength(80);
        _ = builder.Property(e => e.SpouseWorkStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ReligionCode).HasMaxLength(30);
        _ = builder.Property(e => e.DepartmentName).HasMaxLength(255);
        _ = builder.Property(e => e.WorkScheduleCode).HasMaxLength(255);
        _ = builder.Property(e => e.TimeRecordingMode).HasMaxLength(255);
        _ = builder.Property(e => e.LegalMaxWeeklyHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.WorkDaysPerWeek);
        _ = builder.Property(e => e.TimeRecordingAgreementDate);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId }).IsUnique();
    }
}
