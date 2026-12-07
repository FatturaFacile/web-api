// <copyright file="EnasarcoErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// The refusals of the ENASARCO parameters and statements.
/// </summary>
public static class EnasarcoErrors
{
    /// <summary>
    /// Creates the refusal of a statement that needs parameters that were not saved.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="agentType">The agent type.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException MissingParameters(int year, string agentType) =>
        RequestValidationException.ForField("agent_type", string.Create(CultureInfo.InvariantCulture, $"There are no ENASARCO parameters for {year} and the agent type [{agentType}]."));
}
