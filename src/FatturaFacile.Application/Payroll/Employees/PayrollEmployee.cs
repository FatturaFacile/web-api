// <copyright file="PayrollEmployee.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Common;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Payroll.Employees;

/// <summary>
/// The payroll view of an employee, composed from <see cref="Domain.HumanResources.Employee"/>, the payroll employee profile,
/// the employment contract and its salary components. It is not persisted as such: <see cref="IPayrollEmployeeStore"/>
/// reads and writes the underlying records.
/// </summary>
public sealed class PayrollEmployee : ITenantScopedEntity
{

    /// <summary>
    /// Gets or sets the primary key identifier.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the mandatory owning tenant identifier.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Gets or sets the employee internal badge or serial number (e.g., "EMP-001").
    /// </summary>
    public string EmployeeNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the employee given first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the employee family last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the corporate email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the mobile or phone number.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the National Insurance Number / AVS No (Switzerland) or Codice Fiscale (Italy).
    /// </summary>
    public string? SocialSecurityNumber { get; set; }

    /// <summary>
    /// Gets or sets the department or organizational unit name.
    /// </summary>
    public string? DepartmentName { get; set; }

    /// <summary>
    /// Gets or sets the organizational role or job title.
    /// </summary>
    public string? JobTitle { get; set; }

    /// <summary>
    /// Gets or sets the employment status ("active", "onboarding", "suspended", "terminated").
    /// </summary>
    public string EmploymentStatus { get; set; } = "active";

    /// <summary>
    /// Gets or sets the employment classification ("full_time", "part_time", "contractor", "hourly").
    /// </summary>
    public string EmploymentType { get; set; } = "full_time";

    /// <summary>
    /// Gets or sets the start date of employment.
    /// </summary>
    public DateTime HireDate { get; set; } = DateTime.Today;

    /// <summary>
    /// Gets or sets the contract termination date if applicable.
    /// </summary>
    public DateTime? TerminationDate { get; set; }

    /// <summary>
    /// Gets or sets the annual gross compensation base salary (RAL).
    /// </summary>
    public decimal BaseAnnualSalary { get; set; }

    /// <summary>
    /// Gets or sets the standard hourly cost rate.
    /// </summary>
    public decimal HourlyCostRate { get; set; }

    /// <summary>
    /// Gets or sets the payroll compensation currency ("CHF", "EUR").
    /// </summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>
    /// Gets or sets the Full-Time Equivalent workload ratio (e.g. 1.0 for 100%, 0.8 for 80%).
    /// </summary>
    public decimal FteRatio { get; set; } = 1.0m;

    /// <summary>
    /// Gets or sets the work schedule template code (e.g. "STD-40H", "STD-42H").
    /// </summary>
    public string WorkScheduleCode { get; set; } = "STD-40H";

    /// <summary>
    /// Gets or sets the employee date of birth (drives Swiss AHV/ALV age rules and BVG age credits).
    /// </summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>
    /// Gets or sets the number of salary installments per year (12, 13 or 14 mensilità).
    /// </summary>
    public int SalaryInstallmentsPerYear { get; set; } = 12;

    /// <summary>
    /// Gets or sets a value indicating whether the contract is fixed-term (affects Italian minimum work deduction).
    /// </summary>
    public bool IsFixedTermContract { get; set; }

    /// <summary>
    /// Gets or sets the Swiss canton of work (for withholding tax tariffs and family allowance fund).
    /// </summary>
    public string? WorkCanton { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the employee is subject to Swiss withholding tax (Quellensteuer / imposta alla fonte).
    /// </summary>
    public bool IsWithholdingTaxSubject { get; set; }

    /// <summary>
    /// Gets or sets the cantonal withholding tax tariff code (e.g. "A0N", "B1Y").
    /// </summary>
    public string? WithholdingTaxCode { get; set; }

    /// <summary>
    /// Gets or sets the withholding tax rate in percent taken from the official cantonal tariff for this employee.
    /// </summary>
    public decimal? WithholdingTaxRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the employee non-occupational accident insurance rate in percent (UVG/LAINF NBU, insurer specific).
    /// </summary>
    public decimal NonOccupationalAccidentRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the employer occupational accident insurance rate in percent (UVG/LAINF BU, insurer specific).
    /// </summary>
    public decimal OccupationalAccidentRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the employee daily sickness allowance insurance rate in percent (KTG/IGM, insurer specific).
    /// </summary>
    public decimal DailySicknessRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the employer family compensation fund rate in percent (FAK/CAF, canton specific).
    /// </summary>
    public decimal FamilyAllowanceFundRatePercent { get; set; }

    /// <summary>
    /// Gets or sets an optional pension fund employee rate in percent applied to the coordinated salary.
    /// When null the BVG/LPP statutory minimum age credits are used (employee pays half).
    /// </summary>
    public decimal? PensionFundEmployeeRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the Italian regional IRPEF surcharge rate in percent (addizionale regionale).
    /// </summary>
    public decimal RegionalSurchargeRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the Italian municipal IRPEF surcharge rate in percent (addizionale comunale).
    /// </summary>
    public decimal MunicipalSurchargeRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the gender ("M" or "F"), for the AHV reference age.
    /// </summary>
    public string? Gender { get; set; }

    /// <summary>
    /// Gets or sets the nationality (ISO country code).
    /// </summary>
    public string? Nationality { get; set; }

    /// <summary>
    /// Gets or sets the residence permit: CH (Swiss), C, B, L, G (cross-border), F, N, S or Ci.
    /// </summary>
    public string? ResidencePermit { get; set; }

    /// <summary>
    /// Gets or sets the country of residence (ISO code).
    /// </summary>
    public string? ResidenceCountry { get; set; } = "CH";

    /// <summary>
    /// Gets or sets the canton of residence (withholding tax canton for residents).
    /// </summary>
    public string? ResidenceCanton { get; set; }

    /// <summary>
    /// Gets or sets the street of the home address.
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// Gets or sets the house number.
    /// </summary>
    public string? HouseNumber { get; set; }

    /// <summary>
    /// Gets or sets the postal code.
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Gets or sets the city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the civil status (single, married, divorced, widowed, registered partnership).
    /// </summary>
    public string? CivilStatus { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether church tax is due (withholding tax tariffs ending with "Y").
    /// </summary>
    public bool ChurchTax { get; set; }

    /// <summary>
    /// Gets or sets the pay type: "monthly" or "hourly".
    /// </summary>
    public string PayType { get; set; } = "monthly";

    /// <summary>
    /// Gets or sets the hourly wage (hourly paid employees).
    /// </summary>
    public decimal HourlyWage { get; set; }

    /// <summary>
    /// Gets or sets the contractual weekly hours.
    /// </summary>
    public decimal WeeklyHours { get; set; } = 42m;

    /// <summary>
    /// Gets or sets the holiday weeks per year (holiday compensation of hourly paid employees).
    /// </summary>
    public int HolidayWeeks { get; set; } = 4;

    /// <summary>
    /// Gets or sets the IBAN for the salary payment.
    /// </summary>
    public string? Iban { get; set; }

    /// <summary>
    /// Gets or sets the working time recording mode: Detailed (art. 73 OLL 1), Simplified (art. 73b) or Waived (art. 73a).
    /// </summary>
    public string TimeRecordingMode { get; set; } = "Detailed";

    /// <summary>
    /// Gets or sets the legal maximum weekly hours (45 for industry, offices, technical staff and large retail; 50 otherwise).
    /// </summary>
    public decimal LegalMaxWeeklyHours { get; set; } = 45m;

    /// <summary>
    /// Gets or sets the working days per week (target time).
    /// </summary>
    public int WorkDaysPerWeek { get; set; } = 5;

    /// <summary>
    /// Gets or sets the date of the agreement allowing simplified recording or the waiver.
    /// </summary>
    public DateTime? TimeRecordingAgreementDate { get; set; }

    /// <summary>
    /// Gets or sets the user account linked to the employee (self-service clocking).
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// Gets or sets the code of the Italian collective agreement (CCNL) applied to the employee.
    /// </summary>
    public string? CollectiveAgreementCode { get; set; }

    /// <summary>
    /// Gets or sets the level of the employee in the collective agreement.
    /// </summary>
    public string? ContractLevel { get; set; }

    /// <summary>
    /// Gets or sets the INPS qualification of the employee (for example 1 = worker, 2 = clerk, 3 = manager, 6 = apprentice).
    /// </summary>
    public string? InpsQualification { get; set; }

    /// <summary>
    /// Gets or sets the code of the region of residence used in the F24 for the regional surcharge.
    /// </summary>
    public string? RegionCode { get; set; }

    /// <summary>
    /// Gets or sets the cadastral code of the municipality of residence used in the F24 for the municipal surcharge.
    /// </summary>
    public string? MunicipalityCode { get; set; }

    /// <summary>
    /// Gets or sets the creation timestamp.
    /// </summary>
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the update timestamp.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the soft delete timestamp.
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Gets the formatted full name of the employee.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Gets or sets the salary components of the employment contract in force (read only for the payroll engines).
    /// </summary>
    public IReadOnlyList<ContractSalaryComponent> SalaryComponents { get; set; } = [];
}
