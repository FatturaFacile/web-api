// <copyright file="PayrollEmployeeProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The payroll profile of an employee as returned to clients.</summary>
public sealed record PayrollEmployeeProfileDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the warnings about the IBAN: iban_checksum_invalid when its check digits are wrong.</summary>
    public IReadOnlyList<string> IbanWarnings { get; init; } = [];

    /// <summary>Gets the Swiss social security (AHV) number.</summary>
    public string? SocialSecurityNumber { get; init; }

    /// <summary>Gets the IBAN the salary is paid to.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the QR-IBAN.</summary>
    public string? QrIban { get; init; }

    /// <summary>Gets the street of the residence.</summary>
    public string? Street { get; init; }

    /// <summary>Gets the house number.</summary>
    public string? HouseNumber { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Gets the city.</summary>
    public string? City { get; init; }

    /// <summary>Gets the gender (M or F).</summary>
    public string? Gender { get; init; }

    /// <summary>Gets the residence permit.</summary>
    public string? ResidencePermit { get; init; }

    /// <summary>Gets the country of residence (ISO 3166-1 alpha-2).</summary>
    public string ResidenceCountry { get; init; } = string.Empty;

    /// <summary>Gets the Swiss canton of residence.</summary>
    public string? ResidenceCanton { get; init; }

    /// <summary>Gets the Swiss canton of work.</summary>
    public string? WorkCanton { get; init; }

    /// <summary>Gets the civil status.</summary>
    public string? CivilStatus { get; init; }

    /// <summary>Gets a value indicating whether the employee pays church tax.</summary>
    public bool ChurchTax { get; init; }

    /// <summary>Gets the way the employee is paid: monthly or hourly.</summary>
    public string PayType { get; init; } = string.Empty;

    /// <summary>Gets the number of salary installments per year.</summary>
    public int SalaryInstallmentsPerYear { get; init; }

    /// <summary>Gets the hourly wage.</summary>
    public string? HourlyWage { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public string WeeklyHours { get; init; } = "0.00";

    /// <summary>Gets the holiday weeks per year.</summary>
    public int HolidayWeeks { get; init; }

    /// <summary>Gets a value indicating whether the contract is fixed term.</summary>
    public bool IsFixedTermContract { get; init; }

    /// <summary>Gets a value indicating whether the employee is subject to withholding tax.</summary>
    public bool IsWithholdingTaxSubject { get; init; }

    /// <summary>Gets the withholding tax code.</summary>
    public string? WithholdingTaxCode { get; init; }

    /// <summary>Gets the withholding tax rate in percent.</summary>
    public string? WithholdingTaxRatePercent { get; init; }

    /// <summary>Gets the non-occupational accident insurance rate in percent.</summary>
    public string? NonOccupationalAccidentRatePercent { get; init; }

    /// <summary>Gets the occupational accident insurance rate in percent.</summary>
    public string? OccupationalAccidentRatePercent { get; init; }

    /// <summary>Gets the daily sickness allowance insurance rate in percent.</summary>
    public string? DailySicknessRatePercent { get; init; }

    /// <summary>Gets the family allowance fund rate in percent.</summary>
    public string? FamilyAllowanceFundRatePercent { get; init; }

    /// <summary>Gets the employee share of the pension fund in percent.</summary>
    public string? PensionFundEmployeeRatePercent { get; init; }

    /// <summary>Gets the regional surcharge rate in percent.</summary>
    public string? RegionalSurchargeRatePercent { get; init; }

    /// <summary>Gets the municipal surcharge rate in percent.</summary>
    public string? MunicipalSurchargeRatePercent { get; init; }

    /// <summary>Gets the code of the collective agreement.</summary>
    public string? CollectiveAgreementCode { get; init; }

    /// <summary>Gets the contract level.</summary>
    public string? ContractLevel { get; init; }

    /// <summary>Gets the Italian social security (INPS) qualification.</summary>
    public string? InpsQualification { get; init; }

    /// <summary>Gets the Italian region code.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets the Italian municipality code for the surcharges.</summary>
    public string? MunicipalityCode { get; init; }

    /// <summary>Gets the place of birth.</summary>
    public string? BirthPlace { get; init; }

    /// <summary>Gets the birth date.</summary>
    public DateOnly? BirthDate { get; init; }

    /// <summary>Gets the Italian tax code.</summary>
    public string? ItalianTaxCode { get; init; }

    /// <summary>Gets the frontier regime: old, new or not_covered.</summary>
    public string? FrontierRegime { get; init; }

    /// <summary>Gets the day the frontier status starts.</summary>
    public DateOnly? FrontierStatusValidFrom { get; init; }

    /// <summary>Gets a value indicating whether the municipality is in the 20 km zone.</summary>
    public bool? FrontierCommuneInZone { get; init; }

    /// <summary>Gets a value indicating whether the worker returns home every day.</summary>
    public bool FrontierReturnsDaily { get; init; }

    /// <summary>Gets a value indicating whether the Swiss share was already applied to the tax basis.</summary>
    public bool FrontierApply80PercentBasis { get; init; }

    /// <summary>Gets a value indicating whether the retiree allowance is waived.</summary>
    public bool WaiveRetireeAllowance { get; init; }

    /// <summary>Gets a value indicating whether the withholding tax basis is extrapolated to a full-time wage.</summary>
    public bool ExtrapolateQstToFullTime { get; init; }

    /// <summary>Gets the share in percent of the full-time work done at other employers.</summary>
    public string OtherEmploymentFtePercent { get; init; } = "0.00";

    /// <summary>Gets the percentage that determines the withholding tax rate.</summary>
    public string? QstRateDeterminingPercent { get; init; }

    /// <summary>Gets the Swiss permit type.</summary>
    public string? SwissPermitType { get; init; }

    /// <summary>Gets the number of the Swiss permit.</summary>
    public string? SwissPermitNumber { get; init; }

    /// <summary>Gets the day the Swiss permit expires.</summary>
    public DateOnly? SwissPermitValidUntil { get; init; }

    /// <summary>Gets the work status of the spouse.</summary>
    public string? SpouseWorkStatus { get; init; }

    /// <summary>Gets the religion code.</summary>
    public string? ReligionCode { get; init; }

    /// <summary>Gets a value indicating whether the employee lives as a single parent in concubinage.</summary>
    public bool SingleParentConcubinage { get; init; }

    /// <summary>Gets the zone of the collective labour agreement.</summary>
    public string? CclZone { get; init; }

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
