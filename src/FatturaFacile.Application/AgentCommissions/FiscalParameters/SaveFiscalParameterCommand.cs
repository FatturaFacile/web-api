// <copyright file="SaveFiscalParameterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Saves the override of a fiscal parameter for the company: the row of the same code, mandate and year is updated, else created.
/// The value and the structured value that are not sent are cleared, like the PHP "updateOrCreate".
/// </summary>
public sealed record SaveFiscalParameterCommand : ICommand<FiscalParameterDto>, ITransactionalRequest
{
    /// <summary>Gets the code, one of the codes of the module.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the mandate the override applies to.</summary>
    public Optional<string?> MandateType { get; init; }

    /// <summary>Gets the first year the override applies to.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the numeric value.</summary>
    public Optional<decimal?> Value { get; init; }

    /// <summary>Gets the structured value.</summary>
    public Optional<JsonElement?> Payload { get; init; }
}
