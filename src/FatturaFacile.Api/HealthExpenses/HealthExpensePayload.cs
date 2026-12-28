// <copyright file="HealthExpensePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HealthExpenses;
using FluentValidation;

namespace FatturaFacile.Api.HealthExpenses;

/// <summary>Reads the request bodies of the Tessera Sanitaria routes, reporting type errors with the rule errors.</summary>
public static class HealthExpensePayload
{
    /// <summary>Reads the body of a flag.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<FlagHealthExpenseCommand> FlagAsync(JsonElement body, IValidator<FlagHealthExpenseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new FlagHealthExpenseCommand
        {
            DocumentType = reader.ReadString(body, "document_type").Value,
            DocumentId = reader.ReadGuid(body, "document_id").Value,
            ExpenseType = reader.ReadString(body, "expense_type").Value,
            ExpenseFlag = reader.ReadString(body, "expense_flag").Value,
            PaymentDate = reader.ReadDateOnly(body, "payment_date").Value,
            IsAdvancePayment = reader.ReadBoolean(body, "is_advance_payment").Value,
            Amount = reader.ReadDecimal(body, "amount").Value,
            TaxRate = reader.ReadDecimal(body, "tax_rate").Value,
            VatNature = reader.ReadString(body, "vat_nature").Value,
            DeviceNumber = reader.ReadString(body, "device_number").Value,
            PatientFiscalCode = reader.ReadString(body, "patient_fiscal_code").Value,
            PatientOpposition = reader.ReadBoolean(body, "patient_opposition").Value,
            PaymentTraceable = reader.ReadBoolean(body, "payment_traceable").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a settings change.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateHealthExpenseSettingsCommand> SettingsAsync(JsonElement body, IValidator<UpdateHealthExpenseSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateHealthExpenseSettingsCommand
        {
            IsEnabled = reader.ReadBoolean(body, "is_enabled").Value,
            SubjectType = reader.ReadString(body, "subject_type").Value,
            OwnerFiscalCode = reader.ReadString(body, "owner_fiscal_code").Value,
            RegionCode = reader.ReadString(body, "region_code").Value,
            AslCode = reader.ReadString(body, "asl_code").Value,
            SsaCode = reader.ReadString(body, "ssa_code").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
