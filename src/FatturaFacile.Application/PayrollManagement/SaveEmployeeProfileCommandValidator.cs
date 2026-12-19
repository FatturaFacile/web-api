// <copyright file="SaveEmployeeProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Features.Payroll.Validators;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveEmployeeProfileCommand"/>: a field that is not sent is not checked, a field that is sent as null needs to allow it.</summary>
public sealed partial class SaveEmployeeProfileCommandValidator : AbstractValidator<SaveEmployeeProfileCommand>
{
    private const int ShortText = 30;
    private const int LongText = 255;
    private const int IbanLength = 34;

    /// <summary>Initializes a new instance of the <see cref="SaveEmployeeProfileCommandValidator"/> class.</summary>
    public SaveEmployeeProfileCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Identity(command, context);
            Address(command, context);
            Codes(command, context);
            Pay(command, context);
            Rates(command, context);
            Flags(command, context);
            Withholding(command, context);
        });
    }

    [GeneratedRegex("^756\\.?\\d{4}\\.?\\d{4}\\.?\\d{2}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AhvNumber { get; }

    [GeneratedRegex("^[A-Z0-9]{16}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TaxCode { get; }

    [GeneratedRegex("^[A-Z][0-9][NY]$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WithholdingCode { get; }

    private static string Label(string field) => field.Replace('_', ' ');

    private static void Text(Optional<string?> value, string field, int maximum, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        if (value.Value is { Length: > 0 } text && text.Length > maximum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {maximum} characters."));
        }
    }

    private static void OneOf(Optional<string?> value, string field, IReadOnlyList<string> allowed, bool nullable, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        if (!value.HasValue)
        {
            return;
        }

        if (value.Value is null)
        {
            if (!nullable)
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }
        }
        else if (!allowed.Contains(value.Value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    private static void Number(Optional<decimal?> value, string field, decimal minimum, decimal maximum, bool nullable, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        if (!value.HasValue)
        {
            return;
        }

        if (value.Value is not { } number)
        {
            if (!nullable)
            {
                context.AddFailure(field, $"The {Label(field)} field must be a number.");
            }
        }
        else if (number < minimum || number > maximum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must be between {minimum} and {maximum}."));
        }
    }

    private static void Whole(Optional<int?> value, string field, int minimum, int maximum, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        if (!value.HasValue)
        {
            return;
        }

        if (value.Value is not { } number)
        {
            context.AddFailure(field, $"The {Label(field)} field must be an integer.");
        }
        else if (number < minimum || number > maximum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must be between {minimum} and {maximum}."));
        }
    }

    private static void Flag(Optional<bool?> value, string field, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        if (value.HasValue && value.Value is null)
        {
            context.AddFailure(field, $"The {Label(field)} field must be true or false.");
        }
    }

    private static void Identity(SaveEmployeeProfileCommand command, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        Text(command.SocialSecurityNumber, "social_security_number", ShortText, context);
        if (command.SocialSecurityNumber.Value is { Length: > 0 } ahv && !AhvNumber.IsMatch(ahv))
        {
            context.AddFailure("social_security_number", "The social security number field format is invalid.");
        }

        Text(command.Iban, "iban", IbanLength, context);
        Text(command.QrIban, "qr_iban", IbanLength, context);
        if (command.QrIban.Value is { Length: > 0 } qr && qr.Length <= IbanLength && !IbanChecks.IsValidQrIban(qr))
        {
            context.AddFailure("qr_iban", "The QR-IBAN is not valid.");
        }

        OneOf(command.Gender, "gender", ["M", "F"], nullable: true, context);
        Text(command.BirthPlace, "birth_place", LongText, context);
        Text(command.CivilStatus, "civil_status", ShortText, context);
        if (command.ItalianTaxCode.Value is { Length: > 0 } tax && !TaxCode.IsMatch(tax))
        {
            context.AddFailure("italian_tax_code", "The italian tax code field format is invalid.");
        }
    }

    private static void Address(SaveEmployeeProfileCommand command, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        Text(command.Street, "street", LongText, context);
        Text(command.HouseNumber, "house_number", 20, context);
        Text(command.PostalCode, "postal_code", 20, context);
        Text(command.City, "city", LongText, context);
        if (command.ResidenceCountry.HasValue && command.ResidenceCountry.Value is not { Length: 2 })
        {
            context.AddFailure("residence_country", "The residence country field must be 2 characters.");
        }

        OneOf(command.ResidenceCanton, "residence_canton", PayrollValidation.Cantons, nullable: true, context);
        OneOf(command.WorkCanton, "work_canton", PayrollValidation.Cantons, nullable: true, context);
        Text(command.MunicipalityCode, "municipality_code", 10, context);
        Text(command.RegionCode, "region_code", 10, context);
    }

    private static void Codes(SaveEmployeeProfileCommand command, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        OneOf(command.ResidencePermit, "residence_permit", PayrollValidation.Permits, nullable: true, context);
        OneOf(command.SwissPermitType, "swiss_permit_type", PayrollValidation.Permits, nullable: true, context);
        OneOf(command.FrontierRegime, "frontier_regime", PayrollFrontierRegimes.All, nullable: true, context);
        Text(command.SwissPermitNumber, "swiss_permit_number", 80, context);
        Text(command.SpouseWorkStatus, "spouse_work_status", ShortText, context);
        Text(command.ReligionCode, "religion_code", ShortText, context);
        Text(command.CclZone, "ccl_zone", ShortText, context);
        Text(command.CollectiveAgreementCode, "collective_agreement_code", ShortText, context);
        Text(command.ContractLevel, "contract_level", ShortText, context);
        Text(command.InpsQualification, "inps_qualification", ShortText, context);
    }

    private static void Pay(SaveEmployeeProfileCommand command, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        OneOf(command.PayType, "pay_type", PayrollPayTypes.All, nullable: false, context);
        Whole(command.SalaryInstallmentsPerYear, "salary_installments_per_year", 12, 14, context);
        Whole(command.HolidayWeeks, "holiday_weeks", 0, 12, context);
        Number(command.HourlyWage, "hourly_wage", 0m, 1_000_000m, nullable: false, context);
        Number(command.WeeklyHours, "weekly_hours", 0m, 80m, nullable: false, context);
        Number(command.OtherEmploymentFtePercent, "other_employment_fte_percent", 0m, 100m, nullable: false, context);
    }

    private static void Rates(SaveEmployeeProfileCommand command, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        Number(command.WithholdingTaxRatePercent, "withholding_tax_rate_percent", 0m, 100m, nullable: true, context);
        Number(command.QstRateDeterminingPercent, "qst_rate_determining_percent", 0m, 100m, nullable: true, context);
        Number(command.NonOccupationalAccidentRatePercent, "non_occupational_accident_rate_percent", 0m, 100m, nullable: true, context);
        Number(command.OccupationalAccidentRatePercent, "occupational_accident_rate_percent", 0m, 100m, nullable: true, context);
        Number(command.DailySicknessRatePercent, "daily_sickness_rate_percent", 0m, 100m, nullable: true, context);
        Number(command.FamilyAllowanceFundRatePercent, "family_allowance_fund_rate_percent", 0m, 100m, nullable: true, context);
        Number(command.PensionFundEmployeeRatePercent, "pension_fund_employee_rate_percent", 0m, 100m, nullable: true, context);
        Number(command.RegionalSurchargeRatePercent, "regional_surcharge_rate_percent", 0m, 100m, nullable: true, context);
        Number(command.MunicipalSurchargeRatePercent, "municipal_surcharge_rate_percent", 0m, 100m, nullable: true, context);
    }

    private static void Flags(SaveEmployeeProfileCommand command, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        Flag(command.ChurchTax, "church_tax", context);
        Flag(command.IsFixedTermContract, "is_fixed_term_contract", context);
        Flag(command.IsWithholdingTaxSubject, "is_withholding_tax_subject", context);
        Flag(command.FrontierReturnsDaily, "frontier_returns_daily", context);
        Flag(command.FrontierApply80PercentBasis, "frontier_apply_80_percent_basis", context);
        Flag(command.WaiveRetireeAllowance, "waive_retiree_allowance", context);
        Flag(command.ExtrapolateQstToFullTime, "extrapolate_qst_to_full_time", context);
        Flag(command.SingleParentConcubinage, "single_parent_concubinage", context);
    }

    private static void Withholding(SaveEmployeeProfileCommand command, ValidationContext<SaveEmployeeProfileCommand> context)
    {
        var code = command.WithholdingTaxCode.Value;
        if (command.IsWithholdingTaxSubject.Value == true && string.IsNullOrEmpty(code))
        {
            context.AddFailure("withholding_tax_code", "The withholding tax code field is required when is withholding tax subject is true.");
        }
        else if (code is { Length: > 0 } && !WithholdingCode.IsMatch(code))
        {
            context.AddFailure("withholding_tax_code", "The withholding tax code field format is invalid.");
        }
    }
}
