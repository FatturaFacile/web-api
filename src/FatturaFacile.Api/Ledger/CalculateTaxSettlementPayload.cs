// <copyright file="CalculateTaxSettlementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the calculation of a VAT settlement (Laravel "CalculateTaxSettlementRequest"): "fiscal_period_id", "period_type",
/// "year" and "period".
/// </summary>
public sealed class CalculateTaxSettlementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CalculateTaxSettlementCommand _command;

    private CalculateTaxSettlementPayload(JsonFieldReader reader, CalculateTaxSettlementCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static CalculateTaxSettlementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CalculateTaxSettlementCommand
        {
            FiscalPeriodId = reader.ReadGuid(body, "fiscal_period_id").Value,
            PeriodType = reader.ReadString(body, "period_type").Value,
            Year = reader.ReadInt(body, "year").Value,
            Period = reader.ReadInt(body, "period").Value,
        };
        return new CalculateTaxSettlementPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CalculateTaxSettlementCommand> ToCommandAsync(IValidator<CalculateTaxSettlementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
