// <copyright file="CalculateWithholdingSettlementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Withholding;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the calculation of a withholding settlement (Laravel "CalculateWithholdingSettlementRequest"): "year" and "month".
/// </summary>
public sealed class CalculateWithholdingSettlementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CalculateWithholdingSettlementCommand _command;

    private CalculateWithholdingSettlementPayload(JsonFieldReader reader, CalculateWithholdingSettlementCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static CalculateWithholdingSettlementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CalculateWithholdingSettlementCommand
        {
            Year = reader.ReadInt(body, "year").Value,
            Month = reader.ReadInt(body, "month").Value,
        };
        return new CalculateWithholdingSettlementPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CalculateWithholdingSettlementCommand> ToCommandAsync(IValidator<CalculateWithholdingSettlementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
