// <copyright file="AnalyticsProvisionRatesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of "PUT receivables/provision/rates": a "rates" object whose properties are the aging bucket keys and whose values
/// are percentages. Reading the body reports the values that are not numbers; the rules run in the validator.
/// </summary>
public sealed class AnalyticsProvisionRatesPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveProvisionRatesCommand _command;

    private AnalyticsProvisionRatesPayload(JsonFieldReader reader, SaveProvisionRatesCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static AnalyticsProvisionRatesPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new AnalyticsProvisionRatesPayload(reader, new SaveProvisionRatesCommand { Rates = reader.ReadDecimalMap(body, "rates") });
    }

    /// <summary>
    /// Builds the command, failing with every field error when the body has type errors.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    public SaveProvisionRatesCommand EnsureTypes(IValidator<SaveProvisionRatesCommand> validator) =>
        _reader.EnsureTypes(_command, validator);
}
