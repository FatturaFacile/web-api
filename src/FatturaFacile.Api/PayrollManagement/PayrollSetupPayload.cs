// <copyright file="PayrollSetupPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the salary certificate and payroll settings routes.</summary>
public static class PayrollSetupPayload
{
    private static readonly JsonElement EmptyObject = JsonElement.Parse("{}");

    /// <summary>Reads the year of the certificates to generate.</summary>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GeneratePayrollCertificatesCommand> GenerateCertificatesAsync(JsonElement? body, IValidator<GeneratePayrollCertificatesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GeneratePayrollCertificatesCommand { Year = reader.ReadInt(Body(body), "year") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the update of the Swiss settings.</summary>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePayrollSwissSettingsCommand> SwissSettingsAsync(JsonElement? body, IValidator<SavePayrollSwissSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new SavePayrollSwissSettingsCommand
        {
            AhvEmployeeRatePercent = reader.ReadDecimal(json, "ahv_employee_rate_percent"),
            AhvEmployerRatePercent = reader.ReadDecimal(json, "ahv_employer_rate_percent"),
            AhvAdministrationCostPercent = reader.ReadDecimal(json, "ahv_administration_cost_percent"),
            AlvEmployeeRatePercent = reader.ReadDecimal(json, "alv_employee_rate_percent"),
            AlvEmployerRatePercent = reader.ReadDecimal(json, "alv_employer_rate_percent"),
            AlvAnnualCeiling = reader.ReadDecimal(json, "alv_annual_ceiling"),
            UvgAnnualCeiling = reader.ReadDecimal(json, "uvg_annual_ceiling"),
            NbuEmployeeRatePercent = reader.ReadDecimal(json, "nbu_employee_rate_percent"),
            BuEmployerRatePercent = reader.ReadDecimal(json, "bu_employer_rate_percent"),
            KtgEmployeeRatePercent = reader.ReadDecimal(json, "ktg_employee_rate_percent"),
            KtgEmployerRatePercent = reader.ReadDecimal(json, "ktg_employer_rate_percent"),
            FakEmployerRatePercent = reader.ReadDecimal(json, "fak_employer_rate_percent"),
            BvgEmployerSharePercent = reader.ReadDecimal(json, "bvg_employer_share_percent"),
            BvgRiskRatePercent = reader.ReadDecimal(json, "bvg_risk_rate_percent"),
            PensionerAllowanceMonthly = reader.ReadDecimal(json, "pensioner_allowance_monthly"),
            DefaultWorkCanton = reader.ReadString(json, "default_work_canton"),
            AhvMemberNumber = reader.ReadString(json, "ahv_member_number"),
            UvgInsurer = reader.ReadString(json, "uvg_insurer"),
            BvgInsurer = reader.ReadString(json, "bvg_insurer"),
            WithholdingDebtorNumbers = reader.ReadStringList(json, "withholding_debtor_numbers"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the update of the Italian settings.</summary>
    /// <param name="body">The body, when one was sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePayrollItalianSettingsCommand> ItalianSettingsAsync(JsonElement? body, IValidator<SavePayrollItalianSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new SavePayrollItalianSettingsCommand
        {
            InpsCompanyNumber = reader.ReadString(json, "inps_company_number"),
            InpsOfficeCode = reader.ReadString(json, "inps_office_code"),
            InailCode = reader.ReadString(json, "inail_code"),
            EmployeeInpsRatePercent = reader.ReadDecimal(json, "employee_inps_rate_percent"),
            EmployerInpsRatePercent = reader.ReadDecimal(json, "employer_inps_rate_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static JsonElement Body(JsonElement? sent) => sent is { ValueKind: JsonValueKind.Object } json ? json : EmptyObject;
}
