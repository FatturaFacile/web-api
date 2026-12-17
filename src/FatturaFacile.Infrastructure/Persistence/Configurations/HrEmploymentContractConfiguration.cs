// <copyright file="HrEmploymentContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EmploymentContract"/> to the hr_employment_contracts table.</summary>
public sealed class HrEmploymentContractConfiguration : IEntityTypeConfiguration<EmploymentContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EmploymentContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_employment_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContractNumber).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.ContractType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.JobTitle).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.WeeklyHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.FtePercentage).HasPrecision(6, 2);
        _ = builder.Property(e => e.BaseAnnualSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.HourlyRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.LoadedHourlyCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.JobGradeId);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.ProbationEndDate);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.CollectiveAgreement).HasMaxLength(120);
        _ = builder.Property(e => e.LevelCode).HasMaxLength(40);
        _ = builder.Property(e => e.SupersededByContractId);
        _ = builder.Property(e => e.Terms);
        _ = builder.Property(e => e.Notes).HasMaxLength(5000);
        _ = builder.Property(e => e.NoticePeriodValue);
        _ = builder.Property(e => e.NoticePeriodUnit).HasMaxLength(8);
        _ = builder.Property(e => e.NoticePeriodEmployerValue);
        _ = builder.Property(e => e.NoticePeriodEmployerUnit).HasMaxLength(8);
        _ = builder.Property(e => e.NoticePeriodEmployeeValue);
        _ = builder.Property(e => e.NoticePeriodEmployeeUnit).HasMaxLength(8);
        _ = builder.Property(e => e.NoticePeriodBasis).HasMaxLength(24);
        _ = builder.Property(e => e.NoticeEndDate);
        _ = builder.Property(e => e.InstallmentsPerYear);
        _ = builder.Property(e => e.MonthlyGrossSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.WorkLocation).HasMaxLength(160);
        _ = builder.Property(e => e.ChWithholdingTaxApplicable);
        _ = builder.Property(e => e.ChQuellensteuerTariffCode).HasMaxLength(16);
        _ = builder.Property(e => e.ChBvgLppPlan).HasMaxLength(120);
        _ = builder.Property(e => e.ChUvgLaaCategory).HasMaxLength(64);
        _ = builder.Property(e => e.ChKtgIjmRate).HasPrecision(6, 4);
        _ = builder.Property(e => e.ItTfrDestination).HasMaxLength(64);
        _ = builder.Property(e => e.ItInpsMatricola).HasMaxLength(64);
        _ = builder.Property(e => e.ItInailPatCode).HasMaxLength(64);
        _ = builder.Property(e => e.ItIrpefMunicipalSurchargeRate).HasPrecision(6, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContractNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
