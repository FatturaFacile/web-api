// <copyright file="UsTaxRatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of a sales tax rate (Laravel "UsTaxController@storeRate" and "updateRate"): "rate_percent", "effective_from",
/// "effective_to" and "applies_to_shipping".
/// </summary>
public sealed class UsTaxRatePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveUsTaxRateCommand _command;

    private UsTaxRatePayload(JsonFieldReader reader, SaveUsTaxRateCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static UsTaxRatePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveUsTaxRateCommand
        {
            RatePercent = reader.ReadDecimal(body, "rate_percent"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            AppliesToShipping = reader.ReadBoolean(body, "applies_to_shipping"),
        };
        return new UsTaxRatePayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="jurisdictionId">The jurisdiction of a new rate, or <see langword="null"/>.</param>
    /// <param name="rateId">The rate to update, or <see langword="null"/> to add one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveUsTaxRateCommand> ToCommandAsync(Guid? jurisdictionId, Guid? rateId, IValidator<SaveUsTaxRateCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { JurisdictionId = jurisdictionId, RateId = rateId }, validator, cancellationToken);
}
