// <copyright file="PayrollEmployeeMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.Payroll.Employees;

/// <summary>
/// Composes the payroll view of an employee from the stored records and writes it back to them.
/// Precedence on read: the employment contract in force for the contractual terms, then the payroll profile, then
/// the employee master data.
/// </summary>
public static class PayrollEmployeeMapper
{
    private const string FixedTerm = "fixed_term";

    private const string Permanent = "permanent";

    /// <summary>
    /// Picks the contract in force: the active ones first, then the latest start.
    /// </summary>
    /// <param name="contracts">The contracts of one employee.</param>
    /// <returns>The contract, or <see langword="null"/>.</returns>
    public static EmploymentContract? ContractInForce(IEnumerable<EmploymentContract> contracts) =>
        contracts.OrderByDescending(static c => c.IsActive).ThenByDescending(static c => c.StartDate).FirstOrDefault();

    /// <summary>
    /// Composes the payroll view of an employee.
    /// </summary>
    /// <param name="employee">The employee.</param>
    /// <param name="profile">The payroll profile, when there is one.</param>
    /// <param name="contract">The contract in force, when there is one.</param>
    /// <param name="components">The salary components of that contract.</param>
    /// <returns>The payroll view.</returns>
    public static PayrollEmployee Compose(
        Employee employee,
        PayrollEmployeeProfile? profile,
        EmploymentContract? contract,
        IReadOnlyList<ContractSalaryComponent> components)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(components);

        var record = ComposeMaster(employee);
        record.SalaryComponents = components;
        ApplyProfile(record, employee, profile);
        ApplyContract(record, contract);
        return record;
    }

    /// <summary>
    /// Writes the master data of the payroll view to the employee.
    /// </summary>
    /// <param name="record">The payroll view.</param>
    /// <param name="employee">The employee to update.</param>
    public static void Apply(PayrollEmployee record, Employee employee)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(employee);

        employee.EmployeeNumber = record.EmployeeNumber;
        employee.FirstName = record.FirstName;
        employee.LastName = record.LastName;
        employee.FullName = record.FullName;
        employee.WorkEmail = record.Email ?? string.Empty;
        employee.Phone = record.Phone;
        employee.Nationality = record.Nationality ?? string.Empty;
        employee.EmploymentStatus = record.EmploymentStatus;
        employee.EmploymentType = record.EmploymentType;
        employee.HireDate = DateOnly.FromDateTime(record.HireDate);
        employee.TerminationDate = ToDay(record.TerminationDate);
        employee.BaseAnnualSalary = record.BaseAnnualSalary;
        employee.HourlyCostRate = record.HourlyCostRate;
        employee.Currency = record.Currency;
        employee.FteRatio = record.FteRatio;
        employee.UserId = record.UserId;
    }

    /// <summary>
    /// Writes the payroll data of the payroll view to the payroll profile.
    /// </summary>
    /// <param name="record">The payroll view.</param>
    /// <param name="profile">The profile to update.</param>
    public static void Apply(PayrollEmployee record, PayrollEmployeeProfile profile)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(profile);

        ApplyIdentity(record, profile);
        ApplyTerms(record, profile);
        ApplyRates(record, profile);
    }

    /// <summary>
    /// Writes the contractual terms of the payroll view to an employment contract.
    /// </summary>
    /// <param name="record">The payroll view.</param>
    /// <param name="contract">The contract to update.</param>
    public static void Apply(PayrollEmployee record, EmploymentContract contract)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(contract);

        if (record.IsFixedTermContract)
        {
            contract.ContractType = FixedTerm;
        }
        else if (string.Equals(contract.ContractType, FixedTerm, StringComparison.Ordinal))
        {
            contract.ContractType = Permanent;
        }

        contract.JobTitle = record.JobTitle ?? string.Empty;
        contract.EndDate = ToDay(record.TerminationDate);
        contract.WeeklyHours = record.WeeklyHours;
        contract.FtePercentage = record.FteRatio * 100m;
        contract.BaseAnnualSalary = record.BaseAnnualSalary;
        contract.HourlyRate = record.HourlyWage;
        contract.LoadedHourlyCost = record.HourlyCostRate;
        contract.Currency = record.Currency;
        contract.InstallmentsPerYear = record.SalaryInstallmentsPerYear;
        contract.CollectiveAgreement = record.CollectiveAgreementCode;
        contract.LevelCode = record.ContractLevel;
        contract.ChWithholdingTaxApplicable = record.IsWithholdingTaxSubject;
        contract.ChQuellensteuerTariffCode = record.WithholdingTaxCode;
    }

    private static DateOnly? ToDay(DateTime? value) => value is { } day ? DateOnly.FromDateTime(day) : null;

    private static DateTime ToDate(DateOnly day) => day.ToDateTime(TimeOnly.MinValue);

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

    private static PayrollEmployee ComposeMaster(Employee employee) => new()
    {
        Id = employee.Id,
        TenantId = employee.TenantId ?? Guid.Empty,
        EmployeeNumber = employee.EmployeeNumber,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        Email = NullIfEmpty(employee.WorkEmail),
        Phone = employee.Phone,
        Nationality = NullIfEmpty(employee.Nationality),
        EmploymentStatus = employee.EmploymentStatus,
        EmploymentType = employee.EmploymentType,
        HireDate = ToDate(employee.HireDate),
        TerminationDate = employee.TerminationDate is { } end ? ToDate(end) : null,
        BaseAnnualSalary = employee.BaseAnnualSalary,
        HourlyCostRate = employee.HourlyCostRate,
        Currency = employee.Currency,
        FteRatio = employee.FteRatio,
        UserId = employee.UserId,
        CreatedAt = employee.CreatedAt,
        UpdatedAt = employee.UpdatedAt,
        DeletedAt = employee.DeletedAt,
    };

    private static void ApplyProfile(PayrollEmployee record, Employee employee, PayrollEmployeeProfile? profile)
    {
        record.SocialSecurityNumber = profile?.SocialSecurityNumber ?? employee.SwissAhvNumber ?? employee.ItalianCodiceFiscale;
        record.Iban = profile?.Iban ?? employee.Iban;

        if (profile is null)
        {
            return;
        }

        record.DepartmentName = profile.DepartmentName;
        record.WorkScheduleCode = profile.WorkScheduleCode ?? record.WorkScheduleCode;
        record.DateOfBirth = profile.BirthDate is { } birth ? ToDate(birth) : null;
        record.SalaryInstallmentsPerYear = profile.SalaryInstallmentsPerYear;
        record.IsFixedTermContract = profile.IsFixedTermContract;
        record.WorkCanton = profile.WorkCanton;
        record.IsWithholdingTaxSubject = profile.IsWithholdingTaxSubject;
        record.WithholdingTaxCode = profile.WithholdingTaxCode;
        record.WithholdingTaxRatePercent = profile.WithholdingTaxRatePercent;
        record.NonOccupationalAccidentRatePercent = profile.NonOccupationalAccidentRatePercent ?? 0m;
        record.OccupationalAccidentRatePercent = profile.OccupationalAccidentRatePercent ?? 0m;
        record.DailySicknessRatePercent = profile.DailySicknessRatePercent ?? 0m;
        record.FamilyAllowanceFundRatePercent = profile.FamilyAllowanceFundRatePercent ?? 0m;
        record.PensionFundEmployeeRatePercent = profile.PensionFundEmployeeRatePercent;
        record.RegionalSurchargeRatePercent = profile.RegionalSurchargeRatePercent ?? 0m;
        record.MunicipalSurchargeRatePercent = profile.MunicipalSurchargeRatePercent ?? 0m;
        record.Gender = profile.Gender;
        record.ResidencePermit = profile.ResidencePermit;
        record.ResidenceCountry = profile.ResidenceCountry;
        record.ResidenceCanton = profile.ResidenceCanton;
        record.Street = profile.Street;
        record.HouseNumber = profile.HouseNumber;
        record.PostalCode = profile.PostalCode;
        record.City = profile.City;
        record.CivilStatus = profile.CivilStatus;
        record.ChurchTax = profile.ChurchTax;
        record.PayType = profile.PayType;
        record.HourlyWage = profile.HourlyWage ?? 0m;
        record.WeeklyHours = profile.WeeklyHours;
        record.HolidayWeeks = profile.HolidayWeeks;
        record.TimeRecordingMode = profile.TimeRecordingMode ?? record.TimeRecordingMode;
        record.LegalMaxWeeklyHours = profile.LegalMaxWeeklyHours ?? record.LegalMaxWeeklyHours;
        record.WorkDaysPerWeek = profile.WorkDaysPerWeek ?? record.WorkDaysPerWeek;
        record.TimeRecordingAgreementDate = profile.TimeRecordingAgreementDate is { } agreement ? ToDate(agreement) : null;
        record.CollectiveAgreementCode = profile.CollectiveAgreementCode;
        record.ContractLevel = profile.ContractLevel;
        record.InpsQualification = profile.InpsQualification;
        record.RegionCode = profile.RegionCode;
        record.MunicipalityCode = profile.MunicipalityCode;
    }

    private static void ApplyContract(PayrollEmployee record, EmploymentContract? contract)
    {
        if (contract is null)
        {
            return;
        }

        record.JobTitle = NullIfEmpty(contract.JobTitle);
        record.WeeklyHours = contract.WeeklyHours;
        record.SalaryInstallmentsPerYear = contract.InstallmentsPerYear;
        record.IsFixedTermContract = string.Equals(contract.ContractType, FixedTerm, StringComparison.Ordinal);

        if (contract.BaseAnnualSalary > 0m)
        {
            record.BaseAnnualSalary = contract.BaseAnnualSalary;
        }

        if (record.HourlyWage == 0m)
        {
            record.HourlyWage = contract.HourlyRate;
        }

        record.CollectiveAgreementCode ??= contract.CollectiveAgreement;
        record.ContractLevel ??= contract.LevelCode;
        record.IsWithholdingTaxSubject |= contract.ChWithholdingTaxApplicable;
        record.WithholdingTaxCode ??= contract.ChQuellensteuerTariffCode;
    }

    private static void ApplyIdentity(PayrollEmployee record, PayrollEmployeeProfile profile)
    {
        profile.SocialSecurityNumber = record.SocialSecurityNumber;
        profile.Iban = record.Iban;
        profile.DepartmentName = record.DepartmentName;
        profile.BirthDate = ToDay(record.DateOfBirth);
        profile.Gender = record.Gender;
        profile.ResidencePermit = record.ResidencePermit;
        profile.ResidenceCountry = record.ResidenceCountry ?? "CH";
        profile.ResidenceCanton = record.ResidenceCanton;
        profile.Street = record.Street;
        profile.HouseNumber = record.HouseNumber;
        profile.PostalCode = record.PostalCode;
        profile.City = record.City;
        profile.CivilStatus = record.CivilStatus;
        profile.ChurchTax = record.ChurchTax;
    }

    private static void ApplyTerms(PayrollEmployee record, PayrollEmployeeProfile profile)
    {
        profile.WorkScheduleCode = record.WorkScheduleCode;
        profile.SalaryInstallmentsPerYear = record.SalaryInstallmentsPerYear;
        profile.IsFixedTermContract = record.IsFixedTermContract;
        profile.WorkCanton = record.WorkCanton;
        profile.PayType = record.PayType;
        profile.HourlyWage = record.HourlyWage;
        profile.WeeklyHours = record.WeeklyHours;
        profile.HolidayWeeks = record.HolidayWeeks;
        profile.TimeRecordingMode = record.TimeRecordingMode;
        profile.LegalMaxWeeklyHours = record.LegalMaxWeeklyHours;
        profile.WorkDaysPerWeek = record.WorkDaysPerWeek;
        profile.TimeRecordingAgreementDate = ToDay(record.TimeRecordingAgreementDate);
        profile.CollectiveAgreementCode = record.CollectiveAgreementCode;
        profile.ContractLevel = record.ContractLevel;
        profile.InpsQualification = record.InpsQualification;
        profile.RegionCode = record.RegionCode;
        profile.MunicipalityCode = record.MunicipalityCode;
    }

    private static void ApplyRates(PayrollEmployee record, PayrollEmployeeProfile profile)
    {
        profile.IsWithholdingTaxSubject = record.IsWithholdingTaxSubject;
        profile.WithholdingTaxCode = record.WithholdingTaxCode;
        profile.WithholdingTaxRatePercent = record.WithholdingTaxRatePercent;
        profile.NonOccupationalAccidentRatePercent = record.NonOccupationalAccidentRatePercent;
        profile.OccupationalAccidentRatePercent = record.OccupationalAccidentRatePercent;
        profile.DailySicknessRatePercent = record.DailySicknessRatePercent;
        profile.FamilyAllowanceFundRatePercent = record.FamilyAllowanceFundRatePercent;
        profile.PensionFundEmployeeRatePercent = record.PensionFundEmployeeRatePercent;
        profile.RegionalSurchargeRatePercent = record.RegionalSurchargeRatePercent;
        profile.MunicipalSurchargeRatePercent = record.MunicipalSurchargeRatePercent;
    }
}
