// <copyright file="TreasuryFlowsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Treasury.FxRisk;
using FatturaFacile.Application.Treasury.OpenBanking;
using FatturaFacile.Application.Treasury.PaymentFlows;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>Reads the JSON bodies of the open banking, payment flow and exchange forms.</summary>
public static class TreasuryFlowsPayload
{
    /// <summary>Reads a consent request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateOpenBankingConsentCommand> CreateConsentAsync(JsonElement body, IValidator<CreateOpenBankingConsentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateOpenBankingConsentCommand { Iban = reader.ReadString(body, "iban") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a payment to initiate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<InitiateOpenBankingPaymentCommand> InitiatePaymentAsync(JsonElement body, IValidator<InitiateOpenBankingPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new InitiateOpenBankingPaymentCommand
        {
            ConsentId = reader.ReadGuid(body, "consent_id"),
            CreditorIban = reader.ReadString(body, "creditor_iban"),
            CreditorName = reader.ReadString(body, "creditor_name"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            RemittanceInformation = reader.ReadString(body, "remittance_information"),
            PassiveInvoiceId = reader.ReadGuid(body, "passive_invoice_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the period of a pull; the body is optional.</summary>
    /// <param name="consentId">The consent.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SyncOpenBankingConsentCommand> SyncAsync(Guid consentId, JsonElement? body, IValidator<SyncOpenBankingConsentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SyncOpenBankingConsentCommand(consentId);
        if (body is { ValueKind: JsonValueKind.Object } sent)
        {
            command = command with
            {
                From = reader.ReadDateOnly(sent, "from"),
                To = reader.ReadDateOnly(sent, "to"),
                AutoReconcile = reader.ReadBoolean(sent, "auto_reconcile"),
            };
        }

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a payment file to preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<PreviewPaymentFlowQuery> PreviewFlowAsync(JsonElement body, IValidator<PreviewPaymentFlowQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewPaymentFlowQuery
        {
            Flow = reader.ReadString(body, "flow"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            ExecutionDate = reader.ReadDateOnly(body, "execution_date"),
            Currency = reader.ReadString(body, "currency"),
            Cuc = reader.ReadString(body, "cuc"),
            CategoryPurpose = reader.ReadString(body, "category_purpose"),
            ChargeBearer = reader.ReadString(body, "charge_bearer"),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a payment batch to create from a flow.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreatePaymentFlowBatchCommand> CreateFlowBatchAsync(JsonElement body, IValidator<CreatePaymentFlowBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePaymentFlowBatchCommand
        {
            Flow = reader.ReadString(body, "flow"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            ExecutionDate = reader.ReadDateOnly(body, "execution_date"),
            Currency = reader.ReadString(body, "currency"),
            Cuc = reader.ReadString(body, "cuc"),
            CategoryPurpose = reader.ReadString(body, "category_purpose"),
            ChargeBearer = reader.ReadString(body, "charge_bearer"),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a revaluation of the bank balances.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RevalueBankFxCommand> RevalueAsync(JsonElement body, IValidator<RevalueBankFxCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RevalueBankFxCommand
        {
            PeriodEndDate = reader.ReadDateOnly(body, "period_end_date"),
            Currency = reader.ReadString(body, "currency"),
            SpotRate = reader.ReadDecimal(body, "spot_rate"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PaymentFlowLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new PaymentFlowLineInput(
            reader.ReadString(line, "recipient_name", key + "recipient_name").Value,
            reader.ReadString(line, "recipient_iban", key + "recipient_iban").Value,
            reader.ReadString(line, "recipient_bic", key + "recipient_bic").Value,
            reader.ReadDecimal(line, "amount", key + "amount").Value,
            reader.ReadString(line, "currency", key + "currency").Value,
            reader.ReadString(line, "remittance_reference", key + "remittance_reference").Value,
            reader.ReadString(line, "structured_creditor_ref", key + "structured_creditor_ref").Value,
            reader.ReadString(line, "end_to_end_id", key + "end_to_end_id").Value,
            reader.ReadGuid(line, "invoice_id", key + "invoice_id").Value);
    }
}
