// <copyright file="PayrollProfilePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the employee profile, the family allowance rate and the construction parameters endpoints of the payroll module.</summary>
public static class PayrollProfilePayload
{
    /// <summary>Reads the body of <see cref="SaveEmployeeProfileCommand"/>.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveEmployeeProfileCommand> ProfileAsync(Guid employeeId, JsonElement body, IValidator<SaveEmployeeProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveEmployeeProfileCommand
        {
            EmployeeId = employeeId,
            SocialSecurityNumber = reader.ReadString(body, "social_security_number"),
            Iban = reader.ReadString(body, "iban"),
            QrIban = reader.ReadString(body, "qr_iban"),
            Street = reader.ReadString(body, "street"),
            HouseNumber = reader.ReadString(body, "house_number"),
            PostalCode = reader.ReadString(body, "postal_code"),
            City = reader.ReadString(body, "city"),
            Gender = reader.ReadString(body, "gender"),
            ResidencePermit = reader.ReadString(body, "residence_permit"),
            ResidenceCountry = reader.ReadString(body, "residence_country"),
            ResidenceCanton = reader.ReadString(body, "residence_canton"),
            WorkCanton = reader.ReadString(body, "work_canton"),
            CivilStatus = reader.ReadString(body, "civil_status"),
            ChurchTax = reader.ReadBoolean(body, "church_tax"),
            PayType = reader.ReadString(body, "pay_type"),
            SalaryInstallmentsPerYear = reader.ReadInt(body, "salary_installments_per_year"),
            HourlyWage = reader.ReadDecimal(body, "hourly_wage"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            HolidayWeeks = reader.ReadInt(body, "holiday_weeks"),
            IsFixedTermContract = reader.ReadBoolean(body, "is_fixed_term_contract"),
            IsWithholdingTaxSubject = reader.ReadBoolean(body, "is_withholding_tax_subject"),
            WithholdingTaxCode = reader.ReadString(body, "withholding_tax_code"),
            WithholdingTaxRatePercent = reader.ReadDecimal(body, "withholding_tax_rate_percent"),
            NonOccupationalAccidentRatePercent = reader.ReadDecimal(body, "non_occupational_accident_rate_percent"),
            OccupationalAccidentRatePercent = reader.ReadDecimal(body, "occupational_accident_rate_percent"),
            DailySicknessRatePercent = reader.ReadDecimal(body, "daily_sickness_rate_percent"),
            FamilyAllowanceFundRatePercent = reader.ReadDecimal(body, "family_allowance_fund_rate_percent"),
            PensionFundEmployeeRatePercent = reader.ReadDecimal(body, "pension_fund_employee_rate_percent"),
            RegionalSurchargeRatePercent = reader.ReadDecimal(body, "regional_surcharge_rate_percent"),
            MunicipalSurchargeRatePercent = reader.ReadDecimal(body, "municipal_surcharge_rate_percent"),
            CollectiveAgreementCode = reader.ReadString(body, "collective_agreement_code"),
            ContractLevel = reader.ReadString(body, "contract_level"),
            InpsQualification = reader.ReadString(body, "inps_qualification"),
            RegionCode = reader.ReadString(body, "region_code"),
            MunicipalityCode = reader.ReadString(body, "municipality_code"),
            BirthPlace = reader.ReadString(body, "birth_place"),
            BirthDate = reader.ReadDateOnly(body, "birth_date"),
            ItalianTaxCode = reader.ReadString(body, "italian_tax_code"),
            FrontierRegime = reader.ReadString(body, "frontier_regime"),
            FrontierStatusValidFrom = reader.ReadDateOnly(body, "frontier_status_valid_from"),
            FrontierCommuneInZone = reader.ReadBoolean(body, "frontier_commune_in_zone"),
            FrontierReturnsDaily = reader.ReadBoolean(body, "frontier_returns_daily"),
            FrontierApply80PercentBasis = reader.ReadBoolean(body, "frontier_apply_80_percent_basis"),
            WaiveRetireeAllowance = reader.ReadBoolean(body, "waive_retiree_allowance"),
            ExtrapolateQstToFullTime = reader.ReadBoolean(body, "extrapolate_qst_to_full_time"),
            OtherEmploymentFtePercent = reader.ReadDecimal(body, "other_employment_fte_percent"),
            QstRateDeterminingPercent = reader.ReadDecimal(body, "qst_rate_determining_percent"),
            SwissPermitType = reader.ReadString(body, "swiss_permit_type"),
            SwissPermitNumber = reader.ReadString(body, "swiss_permit_number"),
            SwissPermitValidUntil = reader.ReadDateOnly(body, "swiss_permit_valid_until"),
            SpouseWorkStatus = reader.ReadString(body, "spouse_work_status"),
            ReligionCode = reader.ReadString(body, "religion_code"),
            SingleParentConcubinage = reader.ReadBoolean(body, "single_parent_concubinage"),
            CclZone = reader.ReadString(body, "ccl_zone"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveFamilyAllowanceRateCommand"/>.</summary>
    /// <param name="id">The rate to change, none to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveFamilyAllowanceRateCommand> FamilyAllowanceRateAsync(Guid? id, JsonElement body, IValidator<SaveFamilyAllowanceRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveFamilyAllowanceRateCommand
        {
            Id = id,
            Canton = reader.ReadString(body, "canton"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ChildAllowance = reader.ReadDecimal(body, "child_allowance"),
            EducationAllowance = reader.ReadDecimal(body, "education_allowance"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveConstructionParametersCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveConstructionParametersCommand> ConstructionParametersAsync(JsonElement body, IValidator<SaveConstructionParametersCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveConstructionParametersCommand
        {
            AgreementCode = reader.ReadString(body, "agreement_code"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            AnnualHours = reader.ReadDecimal(body, "annual_hours"),
            AccountingYearStartMonth = reader.ReadInt(body, "accounting_year_start_month"),
            MinimumWages = ReadWages(reader, body),
            Source = reader.ReadString(body, "source"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>?> ReadWages(JsonFieldReader reader, JsonElement body)
    {
        var levels = reader.ReadObject(body, "minimum_wages");
        if (!levels.HasValue)
        {
            return default;
        }

        if (levels.Value is not { } map)
        {
            return new Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>?>(value: null);
        }

        var wages = new Dictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>(StringComparer.Ordinal);
        foreach (var (level, element) in map)
        {
            wages[level] = ReadCategories(reader, element, "minimum_wages." + level);
        }

        return new Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>?>(wages);
    }

    private static Dictionary<string, WageMinimumInput> ReadCategories(JsonFieldReader reader, JsonElement element, string prefix)
    {
        var categories = new Dictionary<string, WageMinimumInput>(StringComparer.Ordinal);
        var map = element.ValueKind == JsonValueKind.Object ? element.Deserialize<Dictionary<string, JsonElement>>() : null;
        if (map is null)
        {
            return categories;
        }

        foreach (var (category, figures) in map)
        {
            var item = figures.ValueKind == JsonValueKind.Object ? figures : JsonSerializer.SerializeToElement(new Dictionary<string, object?>(StringComparer.Ordinal));
            var path = prefix + "." + category + ".";
            categories[category] = new WageMinimumInput
            {
                Monthly = reader.ReadDecimal(item, "monthly", path + "monthly"),
                Hourly = reader.ReadDecimal(item, "hourly", path + "hourly"),
            };
        }

        return categories;
    }
}
