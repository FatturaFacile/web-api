// <copyright file="SaveEmployeeProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the payroll profile of an employee; a field that is not sent is left as it is.</summary>
public sealed record SaveEmployeeProfileCommand : ICommand<PayrollEmployeeProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the Swiss social security (AHV) number.</summary>
    public Optional<string?> SocialSecurityNumber { get; init; }

    /// <summary>Gets the IBAN the salary is paid to.</summary>
    public Optional<string?> Iban { get; init; }

    /// <summary>Gets the QR-IBAN.</summary>
    public Optional<string?> QrIban { get; init; }

    /// <summary>Gets the street of the residence.</summary>
    public Optional<string?> Street { get; init; }

    /// <summary>Gets the house number.</summary>
    public Optional<string?> HouseNumber { get; init; }

    /// <summary>Gets the postal code.</summary>
    public Optional<string?> PostalCode { get; init; }

    /// <summary>Gets the city.</summary>
    public Optional<string?> City { get; init; }

    /// <summary>Gets the gender (M or F).</summary>
    public Optional<string?> Gender { get; init; }

    /// <summary>Gets the residence permit.</summary>
    public Optional<string?> ResidencePermit { get; init; }

    /// <summary>Gets the country of residence (ISO 3166-1 alpha-2).</summary>
    public Optional<string?> ResidenceCountry { get; init; }

    /// <summary>Gets the Swiss canton of residence.</summary>
    public Optional<string?> ResidenceCanton { get; init; }

    /// <summary>Gets the Swiss canton of work.</summary>
    public Optional<string?> WorkCanton { get; init; }

    /// <summary>Gets the civil status.</summary>
    public Optional<string?> CivilStatus { get; init; }

    /// <summary>Gets a value indicating whether the employee pays church tax.</summary>
    public Optional<bool?> ChurchTax { get; init; }

    /// <summary>Gets the way the employee is paid: monthly or hourly.</summary>
    public Optional<string?> PayType { get; init; }

    /// <summary>Gets the number of salary installments per year.</summary>
    public Optional<int?> SalaryInstallmentsPerYear { get; init; }

    /// <summary>Gets the hourly wage.</summary>
    public Optional<decimal?> HourlyWage { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the holiday weeks per year.</summary>
    public Optional<int?> HolidayWeeks { get; init; }

    /// <summary>Gets a value indicating whether the contract is fixed term.</summary>
    public Optional<bool?> IsFixedTermContract { get; init; }

    /// <summary>Gets a value indicating whether the employee is subject to withholding tax.</summary>
    public Optional<bool?> IsWithholdingTaxSubject { get; init; }

    /// <summary>Gets the withholding tax code.</summary>
    public Optional<string?> WithholdingTaxCode { get; init; }

    /// <summary>Gets the withholding tax rate in percent.</summary>
    public Optional<decimal?> WithholdingTaxRatePercent { get; init; }

    /// <summary>Gets the non-occupational accident insurance rate in percent.</summary>
    public Optional<decimal?> NonOccupationalAccidentRatePercent { get; init; }

    /// <summary>Gets the occupational accident insurance rate in percent.</summary>
    public Optional<decimal?> OccupationalAccidentRatePercent { get; init; }

    /// <summary>Gets the daily sickness allowance insurance rate in percent.</summary>
    public Optional<decimal?> DailySicknessRatePercent { get; init; }

    /// <summary>Gets the family allowance fund rate in percent.</summary>
    public Optional<decimal?> FamilyAllowanceFundRatePercent { get; init; }

    /// <summary>Gets the employee share of the pension fund in percent.</summary>
    public Optional<decimal?> PensionFundEmployeeRatePercent { get; init; }

    /// <summary>Gets the regional surcharge rate in percent.</summary>
    public Optional<decimal?> RegionalSurchargeRatePercent { get; init; }

    /// <summary>Gets the municipal surcharge rate in percent.</summary>
    public Optional<decimal?> MunicipalSurchargeRatePercent { get; init; }

    /// <summary>Gets the code of the collective agreement.</summary>
    public Optional<string?> CollectiveAgreementCode { get; init; }

    /// <summary>Gets the contract level.</summary>
    public Optional<string?> ContractLevel { get; init; }

    /// <summary>Gets the Italian social security (INPS) qualification.</summary>
    public Optional<string?> InpsQualification { get; init; }

    /// <summary>Gets the Italian region code.</summary>
    public Optional<string?> RegionCode { get; init; }

    /// <summary>Gets the Italian municipality code for the surcharges.</summary>
    public Optional<string?> MunicipalityCode { get; init; }

    /// <summary>Gets the place of birth.</summary>
    public Optional<string?> BirthPlace { get; init; }

    /// <summary>Gets the birth date.</summary>
    public Optional<DateOnly?> BirthDate { get; init; }

    /// <summary>Gets the Italian tax code.</summary>
    public Optional<string?> ItalianTaxCode { get; init; }

    /// <summary>Gets the frontier regime: old, new or not_covered.</summary>
    public Optional<string?> FrontierRegime { get; init; }

    /// <summary>Gets the day the frontier status starts.</summary>
    public Optional<DateOnly?> FrontierStatusValidFrom { get; init; }

    /// <summary>Gets a value indicating whether the municipality is in the 20 km zone.</summary>
    public Optional<bool?> FrontierCommuneInZone { get; init; }

    /// <summary>Gets a value indicating whether the worker returns home every day.</summary>
    public Optional<bool?> FrontierReturnsDaily { get; init; }

    /// <summary>Gets a value indicating whether the Swiss share was already applied to the tax basis.</summary>
    public Optional<bool?> FrontierApply80PercentBasis { get; init; }

    /// <summary>Gets a value indicating whether the retiree allowance is waived.</summary>
    public Optional<bool?> WaiveRetireeAllowance { get; init; }

    /// <summary>Gets a value indicating whether the withholding tax basis is extrapolated to a full-time wage.</summary>
    public Optional<bool?> ExtrapolateQstToFullTime { get; init; }

    /// <summary>Gets the share in percent of the full-time work done at other employers.</summary>
    public Optional<decimal?> OtherEmploymentFtePercent { get; init; }

    /// <summary>Gets the percentage that determines the withholding tax rate.</summary>
    public Optional<decimal?> QstRateDeterminingPercent { get; init; }

    /// <summary>Gets the Swiss permit type.</summary>
    public Optional<string?> SwissPermitType { get; init; }

    /// <summary>Gets the number of the Swiss permit.</summary>
    public Optional<string?> SwissPermitNumber { get; init; }

    /// <summary>Gets the day the Swiss permit expires.</summary>
    public Optional<DateOnly?> SwissPermitValidUntil { get; init; }

    /// <summary>Gets the work status of the spouse.</summary>
    public Optional<string?> SpouseWorkStatus { get; init; }

    /// <summary>Gets the religion code.</summary>
    public Optional<string?> ReligionCode { get; init; }

    /// <summary>Gets a value indicating whether the employee lives as a single parent in concubinage.</summary>
    public Optional<bool?> SingleParentConcubinage { get; init; }

    /// <summary>Gets the zone of the collective labour agreement.</summary>
    public Optional<string?> CclZone { get; init; }
}
