// <copyright file="TreasurySmartPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Application.Treasury.Collections;
using FatturaFacile.Application.Treasury.SmartReconciliation;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>Reads the bodies of the smart reconciliation, the collections and the manual rates.</summary>
public static class TreasurySmartPayload
{
    /// <summary>Reads a run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunSmartReconciliationCommand> RunAsync(JsonElement body, IValidator<RunSmartReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunSmartReconciliationCommand
        {
            StatementId = reader.ReadGuid(body, "statement_id").Value,
            AutoApply = reader.ReadBoolean(body, "auto_apply").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a receipt of a collection.</summary>
    /// <param name="id">The collection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordCollectionCommand> RecordAsync(Guid id, JsonElement body, IValidator<RecordCollectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordCollectionCommand(id)
        {
            Amount = reader.ReadDecimal(body, "amount").Value,
            CollectionDate = reader.ReadDateOnly(body, "collection_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual rate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateManualRateCommand> RateAsync(JsonElement body, IValidator<CreateManualRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateManualRateCommand
        {
            Base = reader.ReadString(body, "base").Value,
            Quote = reader.ReadString(body, "quote").Value,
            Rate = reader.ReadDecimal(body, "rate").Value,
            ValidOn = reader.ReadDateOnly(body, "valid_on").Value,
            RateType = reader.ReadString(body, "rate_type").Value,
            Reason = reader.ReadString(body, "reason").Value,
            ContractReference = reader.ReadString(body, "contract_reference").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
