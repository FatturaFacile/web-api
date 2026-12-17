// <copyright file="HrEmployeeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Employee"/> to the hr_employees table.</summary>
public sealed class HrEmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_employees");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TerminationReason).HasMaxLength(1000);
        _ = builder.Property(e => e.RehireDate);
        _ = builder.Property(e => e.EmployeeNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.LastName).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.FullName).HasMaxLength(210).IsRequired();
        _ = builder.Property(e => e.WorkEmail).HasMaxLength(180).IsRequired();
        _ = builder.Property(e => e.PersonalEmail).HasMaxLength(1000);
        _ = builder.Property(e => e.Phone).HasMaxLength(1000);
        _ = builder.Property(e => e.Nationality).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.EmploymentStatus).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.EmploymentType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ApprovalStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StatusReason).HasMaxLength(500);
        _ = builder.Property(e => e.StatusPrevious).HasMaxLength(40);
        _ = builder.Property(e => e.EmergencyContact).HasMaxLength(4000);
        _ = builder.Property(e => e.Metadata).HasMaxLength(8000);
        _ = builder.Property(e => e.BaseAnnualSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.HourlyCostRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.FteRatio).HasPrecision(5, 2);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.TeamId);
        _ = builder.Property(e => e.BusinessUnitId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.PositionId);
        _ = builder.Property(e => e.JobGradeId);
        _ = builder.Property(e => e.ManagerId);
        _ = builder.Property(e => e.HireDate);
        _ = builder.Property(e => e.ProbationEndDate);
        _ = builder.Property(e => e.ConfirmationDate);
        _ = builder.Property(e => e.TerminationDate);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.IsEuEeaChCitizen);
        _ = builder.Property(e => e.StatusStartedOn);
        _ = builder.Property(e => e.StatusEndsOn);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmploymentStatus });
        _ = builder.HasIndex(e => new { e.TenantId, e.DepartmentId });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}
