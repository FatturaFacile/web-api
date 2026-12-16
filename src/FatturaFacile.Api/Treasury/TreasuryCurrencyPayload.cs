// <copyright file="TreasuryCurrencyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Currencies.Revaluations;
using FatturaFacile.Application.Currencies.Settings;
using FatturaFacile.Application.Currencies.Sync;
using FatturaFacile.Application.Treasury.SddReturns;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>Reads the bodies of the currency settings, the rate synchronisation, the revaluations and the returned direct debits.</summary>
public static class TreasuryCurrencyPayload
{
    /// <summary>Reads a synchronisation request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RequestRateSyncCommand> SyncAsync(JsonElement? body, IValidator<RequestRateSyncCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RequestRateSyncCommand { Providers = reader.ReadStringList(body ?? default, "providers").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the currency settings.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCurrencySettingsCommand> SettingsAsync(JsonElement body, IValidator<UpdateCurrencySettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var accounts = reader.ReadStructure(body, "revaluation_accounts").Value ?? default;
        var command = new UpdateCurrencySettingsCommand
        {
            ActiveCurrencies = reader.ReadStringList(body, "active_currencies").Value,
            AlertThresholdPercent = reader.ReadDecimal(body, "alert_threshold_percent").Value,
            UnrealizedGainTreatment = reader.ReadString(body, "unrealized_gain_treatment").Value,
            VatRateMethod = reader.ReadString(body, "vat_rate_method").Value,
            UnrealizedGainAccountId = reader.ReadGuid(accounts, "unrealized_gain", "revaluation_accounts.unrealized_gain").Value,
            UnrealizedLossAccountId = reader.ReadGuid(accounts, "unrealized_loss", "revaluation_accounts.unrealized_loss").Value,
            UnrealizedGainProvisionAccountId = reader.ReadGuid(accounts, "unrealized_gain_provision", "revaluation_accounts.unrealized_gain_provision").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a simulation of a revaluation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SimulateFxRevaluationCommand> SimulateAsync(JsonElement body, IValidator<SimulateFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SimulateFxRevaluationCommand
        {
            PeriodEnd = reader.ReadDateOnly(body, "period_end").Value,
            PeriodType = reader.ReadString(body, "period_type").Value,
            Currencies = reader.ReadStringList(body, "currencies").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the posting of a revaluation.</summary>
    /// <param name="id">The revaluation.</param>
    /// <param name="key">The "Idempotency-Key" header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PostFxRevaluationCommand> PostAsync(Guid id, string? key, IValidator<PostFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new PostFxRevaluationCommand(id) { RequestKey = key }, validator, cancellationToken);
    }

    /// <summary>Reads the reversal of a revaluation.</summary>
    /// <param name="id">The revaluation.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReverseFxRevaluationCommand> ReverseAsync(Guid id, JsonElement? body, IValidator<ReverseFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReverseFxRevaluationCommand(id) { ReversalDate = reader.ReadDateOnly(body ?? default, "reversal_date").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a returned debit.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordSddReturnCommand> ReturnAsync(JsonElement body, IValidator<RecordSddReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordSddReturnCommand
        {
            CollectionItemId = reader.ReadGuid(body, "collection_item_id").Value,
            ReasonCode = reader.ReadString(body, "reason_code").Value,
            Description = reader.ReadString(body, "description").Value,
            BankFee = reader.ReadDecimal(body, "bank_fee").Value,
            ValueDate = reader.ReadDateOnly(body, "value_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the import of a pain.002 report, sent as a multipart form.</summary>
    /// <param name="request">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportSddReturnsCommand> ImportReturnsAsync(HttpRequest request, IValidator<ImportSddReturnsCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ImportReturnsCoreAsync(request, validator, cancellationToken);
    }

    private static async Task<ImportSddReturnsCommand> ImportReturnsCoreAsync(HttpRequest request, IValidator<ImportSddReturnsCommand> validator, CancellationToken cancellationToken)
    {
        var form = request.HasFormContentType ? await request.ReadFormAsync(cancellationToken).ConfigureAwait(false) : null;
        var upload = form is null ? null : await TreasuryFilingPayload.UploadAsync(form.Files.GetFile("file"), cancellationToken).ConfigureAwait(false);
        var body = form is null ? default : TreasuryFilingPayload.ToJson(form);
        var reader = new JsonFieldReader();
        var command = new ImportSddReturnsCommand
        {
            File = upload,
            BankFee = reader.ReadDecimal(body, "bank_fee").Value,
            ValueDate = reader.ReadDateOnly(body, "value_date").Value,
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}
