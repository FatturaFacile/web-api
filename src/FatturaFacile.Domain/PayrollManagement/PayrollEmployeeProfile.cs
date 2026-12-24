// <copyright file="PayrollEmployeeProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The payroll profile of an employee: residence, work canton, Swiss permit, withholding code and the cross-border (IT-CH) frontier fields.</summary>
public sealed class PayrollEmployeeProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets or sets the department name kept for employees that are not linked to a department.
    /// </summary>
    public string? DepartmentName { get; set; }

    /// <summary>
    /// Gets or sets the work schedule code.
    /// </summary>
    public string? WorkScheduleCode { get; set; }

    /// <summary>
    /// Gets or sets the working time recording mode (Swiss ordinance 1 on the Labour Act).
    /// </summary>
    public string? TimeRecordingMode { get; set; }

    /// <summary>
    /// Gets or sets the legal maximum weekly working time.
    /// </summary>
    public decimal? LegalMaxWeeklyHours { get; set; }

    /// <summary>
    /// Gets or sets the number of working days per week.
    /// </summary>
    public int? WorkDaysPerWeek { get; set; }

    /// <summary>
    /// Gets or sets the date of the agreement allowing a simplified or waived time recording.
    /// </summary>
    public DateOnly? TimeRecordingAgreementDate { get; set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the country of residence (ISO 3166-1 alpha-2).</summary>
    public string ResidenceCountry { get; set; } = "CH";

    /// <summary>Gets or sets the Swiss canton of work.</summary>
    public string? WorkCanton { get; set; }

    /// <summary>Gets or sets the withholding tax code (tariff letter first).</summary>
    public string? WithholdingTaxCode { get; set; }

    /// <summary>Gets or sets the Swiss permit type.</summary>
    public string? SwissPermitType { get; set; }

    /// <summary>Gets or sets the day the Swiss permit expires.</summary>
    public DateOnly? SwissPermitValidUntil { get; set; }

    /// <summary>Gets or sets the stored frontier regime (see <see cref="PayrollFrontierRegimes"/>).</summary>
    public string? FrontierRegime { get; set; }

    /// <summary>Gets or sets the day the frontier status starts.</summary>
    public DateOnly? FrontierStatusValidFrom { get; set; }

    /// <summary>Gets or sets the day the continuous employment starts.</summary>
    public DateOnly? FrontierContinuousSince { get; set; }

    /// <summary>Gets or sets a value indicating whether the employment was interrupted.</summary>
    public bool FrontierEmploymentInterrupted { get; set; }

    /// <summary>Gets or sets the ISTAT code of the municipality of residence.</summary>
    public string? FrontierMunicipalityIstat { get; set; }

    /// <summary>Gets or sets a value indicating whether the municipality is in the 20 km zone, when known.</summary>
    public bool? FrontierCommuneInZone { get; set; }

    /// <summary>Gets or sets a value indicating whether the worker returns home every day.</summary>
    public bool FrontierReturnsDaily { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the Swiss share (80 %) was already applied to the tax basis.</summary>
    public bool FrontierApply80PercentBasis { get; set; }

    /// <summary>Gets or sets the hourly wage of an employee paid by the hour (construction).</summary>
    public decimal? HourlyWage { get; set; }

    /// <summary>Gets or sets the Swiss social security (AHV) number as the employee gave it.</summary>
    public string? SocialSecurityNumber { get; set; }

    /// <summary>Gets or sets the IBAN the salary is paid to.</summary>
    public string? Iban { get; set; }

    /// <summary>Gets or sets the QR-IBAN.</summary>
    public string? QrIban { get; set; }

    /// <summary>Gets or sets the street of the residence.</summary>
    public string? Street { get; set; }

    /// <summary>Gets or sets the house number.</summary>
    public string? HouseNumber { get; set; }

    /// <summary>Gets or sets the postal code.</summary>
    public string? PostalCode { get; set; }

    /// <summary>Gets or sets the city.</summary>
    public string? City { get; set; }

    /// <summary>Gets or sets the gender (M or F).</summary>
    public string? Gender { get; set; }

    /// <summary>Gets or sets the residence permit.</summary>
    public string? ResidencePermit { get; set; }

    /// <summary>Gets or sets the Swiss canton of residence.</summary>
    public string? ResidenceCanton { get; set; }

    /// <summary>Gets or sets the civil status.</summary>
    public string? CivilStatus { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee pays church tax.</summary>
    public bool ChurchTax { get; set; }

    /// <summary>Gets or sets the way the employee is paid: monthly or hourly.</summary>
    public string PayType { get; set; } = PayrollPayTypes.Monthly;

    /// <summary>Gets or sets the number of salary installments per year.</summary>
    public int SalaryInstallmentsPerYear { get; set; } = 12;

    /// <summary>Gets or sets the weekly hours.</summary>
    public decimal WeeklyHours { get; set; } = 40m;

    /// <summary>Gets or sets the holiday weeks per year.</summary>
    public int HolidayWeeks { get; set; } = 4;

    /// <summary>Gets or sets a value indicating whether the contract is fixed term.</summary>
    public bool IsFixedTermContract { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee is subject to withholding tax.</summary>
    public bool IsWithholdingTaxSubject { get; set; }

    /// <summary>Gets or sets the withholding tax rate in percent that replaces the table.</summary>
    public decimal? WithholdingTaxRatePercent { get; set; }

    /// <summary>Gets or sets the non-occupational accident insurance rate in percent.</summary>
    public decimal? NonOccupationalAccidentRatePercent { get; set; }

    /// <summary>Gets or sets the occupational accident insurance rate in percent.</summary>
    public decimal? OccupationalAccidentRatePercent { get; set; }

    /// <summary>Gets or sets the daily sickness allowance insurance rate in percent.</summary>
    public decimal? DailySicknessRatePercent { get; set; }

    /// <summary>Gets or sets the family allowance fund rate in percent.</summary>
    public decimal? FamilyAllowanceFundRatePercent { get; set; }

    /// <summary>Gets or sets the employee share of the pension fund in percent.</summary>
    public decimal? PensionFundEmployeeRatePercent { get; set; }

    /// <summary>Gets or sets the regional surcharge rate in percent.</summary>
    public decimal? RegionalSurchargeRatePercent { get; set; }

    /// <summary>Gets or sets the municipal surcharge rate in percent.</summary>
    public decimal? MunicipalSurchargeRatePercent { get; set; }

    /// <summary>Gets or sets the code of the collective agreement.</summary>
    public string? CollectiveAgreementCode { get; set; }

    /// <summary>Gets or sets the contract level.</summary>
    public string? ContractLevel { get; set; }

    /// <summary>Gets or sets the Italian social security (INPS) qualification.</summary>
    public string? InpsQualification { get; set; }

    /// <summary>Gets or sets the Italian region code.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets the Italian municipality code for the surcharges.</summary>
    public string? MunicipalityCode { get; set; }

    /// <summary>Gets or sets the place of birth.</summary>
    public string? BirthPlace { get; set; }

    /// <summary>Gets or sets the birth date (it opens the payslip links of the employee).</summary>
    public DateOnly? BirthDate { get; set; }

    /// <summary>Gets or sets the Italian tax code.</summary>
    public string? ItalianTaxCode { get; set; }

    /// <summary>Gets or sets the zone of the collective labour agreement.</summary>
    public string? CclZone { get; set; }

    /// <summary>Gets or sets a value indicating whether the retiree allowance is waived.</summary>
    public bool WaiveRetireeAllowance { get; set; }

    /// <summary>Gets or sets a value indicating whether the withholding tax basis is extrapolated to a full-time wage.</summary>
    public bool ExtrapolateQstToFullTime { get; set; }

    /// <summary>Gets or sets the share in percent of the full-time work done at other employers.</summary>
    public decimal OtherEmploymentFtePercent { get; set; }

    /// <summary>Gets or sets the percentage that determines the withholding tax rate.</summary>
    public decimal? QstRateDeterminingPercent { get; set; }

    /// <summary>Gets or sets the number of the Swiss permit.</summary>
    public string? SwissPermitNumber { get; set; }

    /// <summary>Gets or sets the work status of the spouse.</summary>
    public string? SpouseWorkStatus { get; set; }

    /// <summary>Gets or sets the religion code.</summary>
    public string? ReligionCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee lives as a single parent in concubinage.</summary>
    public bool SingleParentConcubinage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
