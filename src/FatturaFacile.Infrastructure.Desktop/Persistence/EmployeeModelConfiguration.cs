// <copyright file="EmployeeModelConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Infrastructure.Persistence.Configurations;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// Maps the consolidated employee records into the desktop store: the employee, the payroll profile, the employment
/// contract with its salary components, the payroll absences and the children.
/// </summary>
public static class EmployeeModelConfiguration
{
    private const int EncryptedLength = 1000;

    /// <summary>
    /// Applies the shared configurations with snake case columns and the company and soft delete filters.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    /// <param name="currentTenantService">The active company.</param>
    public static void Configure(ModelBuilder modelBuilder, ICurrentTenantService currentTenantService)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(currentTenantService);

        _ = modelBuilder.ApplyConfiguration(new HrEmployeeConfiguration());
        _ = modelBuilder.ApplyConfiguration(new HrEmploymentContractConfiguration());
        _ = modelBuilder.ApplyConfiguration(new HrContractSalaryComponentConfiguration());
        _ = modelBuilder.ApplyConfiguration(new PayrollEmployeeProfileConfiguration());
        _ = modelBuilder.ApplyConfiguration(new PayrollEmployeeChildConfiguration());
        _ = modelBuilder.ApplyConfiguration(new PayrollAbsenceConfiguration());

        _ = Finish(modelBuilder.Entity<Employee>()).HasQueryFilter(x => x.TenantId == currentTenantService.TenantId && x.DeletedAt == null);
        _ = Finish(modelBuilder.Entity<EmploymentContract>()).HasQueryFilter(x => x.TenantId == currentTenantService.TenantId && x.DeletedAt == null);
        _ = Finish(modelBuilder.Entity<ContractSalaryComponent>()).HasQueryFilter(x => x.TenantId == currentTenantService.TenantId && x.DeletedAt == null);
        _ = Finish(modelBuilder.Entity<PayrollEmployeeProfile>()).HasQueryFilter(x => x.TenantId == currentTenantService.TenantId && x.DeletedAt == null);
        _ = Finish(modelBuilder.Entity<PayrollEmployeeChild>()).HasQueryFilter(x => x.TenantId == currentTenantService.TenantId && x.DeletedAt == null);
        _ = Finish(modelBuilder.Entity<PayrollAbsence>()).HasQueryFilter(x => x.TenantId == currentTenantService.TenantId && x.DeletedAt == null);

        KeepLegacyWidths(modelBuilder);
    }

    /// <summary>
    /// Keeps the personal data encrypted at rest, as the previous employee table did.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    /// <param name="converter">The encrypting converter.</param>
    public static void Encrypt(ModelBuilder modelBuilder, ValueConverter<string?, string?> converter)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(converter);

        _ = modelBuilder.Entity<Employee>(b =>
        {
            _ = b.Property(e => e.WorkEmail).HasConversion((ValueConverter)converter);
            _ = b.Property(e => e.Phone).HasConversion((ValueConverter)converter);
            _ = b.Property(e => e.Iban).HasConversion((ValueConverter)converter);
        });

        _ = modelBuilder.Entity<PayrollEmployeeProfile>(b =>
        {
            _ = b.Property(e => e.SocialSecurityNumber).HasConversion((ValueConverter)converter);
            _ = b.Property(e => e.Iban).HasConversion((ValueConverter)converter);
        });
    }

    private static EntityTypeBuilder<TEntity> Finish<TEntity>(EntityTypeBuilder<TEntity> builder)
        where TEntity : BaseEnterpriseEntity
    {
        foreach (var property in builder.Metadata.GetProperties())
        {
            property.SetColumnName(NamingConventions.ToSnakeCase(property.Name));
        }

        return builder;
    }

    /// <summary>
    /// The previous employee table allowed longer values and more precise rates than the server schema, and the
    /// encrypted values are longer than the clear ones: the columns are widened so no migrated value is rejected.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    private static void KeepLegacyWidths(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<Employee>(b =>
        {
            _ = b.Property(e => e.EmployeeNumber).HasMaxLength(255);
            _ = b.Property(e => e.FirstName).HasMaxLength(255);
            _ = b.Property(e => e.LastName).HasMaxLength(255);
            _ = b.Property(e => e.FullName).HasMaxLength(511);
            _ = b.Property(e => e.WorkEmail).HasMaxLength(EncryptedLength);
            _ = b.Property(e => e.Phone).HasMaxLength(EncryptedLength);
            _ = b.Property(e => e.Iban).HasMaxLength(EncryptedLength);
            _ = b.Property(e => e.Nationality).HasMaxLength(255);
            _ = b.Property(e => e.EmploymentStatus).HasMaxLength(255);
            _ = b.Property(e => e.EmploymentType).HasMaxLength(255);
            _ = b.Property(e => e.Currency).HasMaxLength(255);
            _ = b.Property(e => e.FteRatio).HasPrecision(18, 6);
            _ = b.Property(e => e.BaseAnnualSalary).HasPrecision(18, 6);
            _ = b.Property(e => e.HourlyCostRate).HasPrecision(18, 6);

            // The previous table did not enforce unique employee numbers.
            var index = b.Metadata.FindIndex([b.Metadata.FindProperty(nameof(Employee.TenantId))!, b.Metadata.FindProperty(nameof(Employee.EmployeeNumber))!])!;
            index.IsUnique = false;
            index.SetFilter(value: null);
        });

        _ = modelBuilder.Entity<EmploymentContract>(b =>
        {
            _ = b.Property(e => e.JobTitle).HasMaxLength(255);
            _ = b.Property(e => e.Currency).HasMaxLength(255);
            _ = b.Property(e => e.CollectiveAgreement).HasMaxLength(255);
            _ = b.Property(e => e.WeeklyHours).HasPrecision(18, 6);
            _ = b.Property(e => e.FtePercentage).HasPrecision(18, 6);
            _ = b.Property(e => e.BaseAnnualSalary).HasPrecision(18, 6);
            _ = b.Property(e => e.HourlyRate).HasPrecision(18, 6);
            _ = b.Property(e => e.LoadedHourlyCost).HasPrecision(18, 6);
        });

        _ = modelBuilder.Entity<PayrollEmployeeProfile>(b =>
        {
            _ = b.Property(e => e.SocialSecurityNumber).HasMaxLength(EncryptedLength);
            _ = b.Property(e => e.Iban).HasMaxLength(EncryptedLength);

            foreach (var property in b.Metadata.GetProperties().Where(static p => p.ClrType == typeof(string) && p.GetMaxLength() is < 255))
            {
                property.SetMaxLength(255);
            }

            foreach (var property in b.Metadata.GetProperties().Where(static p => (Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType) == typeof(decimal)))
            {
                property.SetPrecision(18);
                property.SetScale(6);
            }
        });

        _ = modelBuilder.Entity<PayrollEmployeeChild>(b =>
        {
            _ = b.Property(e => e.FirstName).HasMaxLength(255);
            _ = b.Property(e => e.LastName).HasMaxLength(255);
        });

        _ = modelBuilder.Entity<PayrollAbsence>(b =>
        {
            _ = b.Property(e => e.AbsenceType).HasMaxLength(255);
            b.Property(e => e.Note).Metadata.SetMaxLength(maxLength: null);
        });
    }
}
