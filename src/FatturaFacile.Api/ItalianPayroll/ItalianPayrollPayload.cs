// <copyright file="ItalianPayrollPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.ItalianPayroll;
using FluentValidation;

namespace FatturaFacile.Api.ItalianPayroll;

/// <summary>Reads the bodies of the Italian payroll routes, reporting the values of the wrong type with the validation errors.</summary>
public static class ItalianPayrollPayload
{
    /// <summary>Reads the body of <see cref="SaveCausalMappingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<SaveCausalMappingsCommand> CausalMappingsAsync(JsonElement body, IValidator<SaveCausalMappingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCausalMappingsCommand
        {
            ConsultantFormat = reader.ReadString(body, "consultant_format").Value,
            Mappings = reader.ReadArray(body, "mappings").Value?.Select((item, index) => new CausalMappingInput(
                reader.ReadString(item, "causal_code", Key("mappings", index, "causal_code")).Value,
                reader.ReadString(item, "external_code", Key("mappings", index, "external_code")).Value)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveGlAccountsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<SaveGlAccountsCommand> GlAccountsAsync(JsonElement body, IValidator<SaveGlAccountsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveGlAccountsCommand
        {
            Accounts = reader.ReadArray(body, "accounts").Value?.Select((item, index) => new GlAccountInput(
                reader.ReadString(item, "role", Key("accounts", index, "role")).Value,
                reader.ReadGuid(item, "account_id", Key("accounts", index, "account_id")).Value)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="StoreItalianPayrollPeriodCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<StoreItalianPayrollPeriodCommand> PeriodAsync(JsonElement body, IValidator<StoreItalianPayrollPeriodCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StoreItalianPayrollPeriodCommand
        {
            LegalEntityId = reader.ReadGuid(body, "legal_entity_id").Value,
            Year = reader.ReadInt(body, "year").Value,
            Month = reader.ReadInt(body, "month").Value,
            IncludeTredicesima = reader.ReadBoolean(body, "include_tredicesima").Value,
            IncludeQuattordicesima = reader.ReadBoolean(body, "include_quattordicesima").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ImportAccountingCommand"/>.</summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<ImportAccountingCommand> AccountingAsync(Guid id, JsonElement body, IValidator<ImportAccountingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ImportAccountingCommand
        {
            PeriodId = id,
            TotalGrossWages = reader.ReadDecimal(body, "total_gross_wages").Value,
            InpsEmployeeWithholding = reader.ReadDecimal(body, "inps_employee_withholding").Value,
            InpsEmployerContribution = reader.ReadDecimal(body, "inps_employer_contribution").Value,
            IrpefWithholding = reader.ReadDecimal(body, "irpef_withholding").Value,
            RegionalMunicipalAddizionali = reader.ReadDecimal(body, "regional_municipal_addizionali").Value,
            TfrMonthlyAccrual = reader.ReadDecimal(body, "tfr_monthly_accrual").Value,
            TfrFondoTesoreriaOrPrevidenza = reader.ReadDecimal(body, "tfr_fondo_tesoreria_or_previdenza").Value,
            InailAccrual = reader.ReadDecimal(body, "inail_accrual").Value,
            NetPayable = reader.ReadDecimal(body, "net_payable").Value,
            CompanyId = reader.ReadGuid(body, "company_id").Value,
            EmployeeNets = reader.ReadArray(body, "employee_nets").Value?.Select((item, index) => new EmployeeNetInput(
                reader.ReadGuid(item, "employee_id", Key("employee_nets", index, "employee_id")).Value,
                reader.ReadDecimal(item, "net_amount", Key("employee_nets", index, "net_amount")).Value)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="OpenMyPayslipCommand"/>.</summary>
    /// <param name="distributionId">The distribution.</param>
    /// <param name="body">The request body.</param>
    /// <param name="ipAddress">The address of the caller.</param>
    /// <param name="userAgent">The user agent of the caller.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<OpenMyPayslipCommand> OpenPayslipAsync(Guid distributionId, JsonElement body, string? ipAddress, string? userAgent, IValidator<OpenMyPayslipCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new OpenMyPayslipCommand
        {
            DistributionId = distributionId,
            DocumentKind = reader.ReadString(body, "document_kind").Value,
            BiometricConfirmed = reader.ReadBoolean(body, "biometric_confirmed").Value,
            IpAddress = ipAddress,
            UserAgent = string.IsNullOrEmpty(userAgent) ? null : userAgent,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ValidateItalianPayrollAttendanceCommand"/>.</summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body (an empty body is accepted).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<ValidateItalianPayrollAttendanceCommand> ValidateAttendanceAsync(Guid id, JsonElement body, IValidator<ValidateItalianPayrollAttendanceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ValidateItalianPayrollAttendanceCommand
        {
            PeriodId = id,
            FringeBenefits = reader.ReadArray(body, "fringe_benefits").Value?.Select((item, index) => new FringeBenefitInput(
                reader.ReadGuid(item, "employee_id", Key("fringe_benefits", index, "employee_id")).Value,
                reader.ReadDecimal(item, "amount", Key("fringe_benefits", index, "amount")).Value)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ExportItalianPayrollAttendanceCommand"/>.</summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<ExportItalianPayrollAttendanceCommand> ExportAttendanceAsync(Guid id, JsonElement body, IValidator<ExportItalianPayrollAttendanceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExportItalianPayrollAttendanceCommand
        {
            PeriodId = id,
            ConsultantFormat = reader.ReadString(body, "consultant_format").Value,
            CompanyCode = reader.ReadString(body, "company_code").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="GenerateItalianPayrollSepaCommand"/>.</summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<GenerateItalianPayrollSepaCommand> SepaAsync(Guid id, JsonElement body, IValidator<GenerateItalianPayrollSepaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateItalianPayrollSepaCommand
        {
            PeriodId = id,
            DebtorName = reader.ReadString(body, "debtor_name").Value,
            DebtorIban = reader.ReadString(body, "debtor_iban").Value,
            DebtorBic = reader.ReadString(body, "debtor_bic").Value,
            ExecutionDate = reader.ReadDateOnly(body, "execution_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the form of <see cref="ImportCedoliniCommand"/>; the command validator checks the file.</summary>
    /// <param name="id">The period.</param>
    /// <param name="upload">The uploaded PDF bundle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<ImportCedoliniCommand> CedoliniAsync(Guid id, IFormFile? upload, CancellationToken cancellationToken) =>
        new() { PeriodId = id, BundlePdf = await ReadBundleAsync(upload, cancellationToken).ConfigureAwait(false) };

    private static async Task<EmployeeDocumentUpload?> ReadBundleAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        // Only one byte more than the limit is read, so an oversized upload fails the size rule without being held whole.
        var buffer = new byte[(int)Math.Min(file.Length, (ImportCedoliniCommandValidator.MaxKilobytes * 1024L) + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new EmployeeDocumentUpload(file.FileName, buffer);
    }

    private static string Key(string list, int index, string field) => string.Create(CultureInfo.InvariantCulture, $"{list}.{index}.{field}");
}
