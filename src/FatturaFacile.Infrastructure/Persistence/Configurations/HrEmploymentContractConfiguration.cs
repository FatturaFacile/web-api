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
        _ = builder.HasIndex(e => new { e.TenantId, e.ContractNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
