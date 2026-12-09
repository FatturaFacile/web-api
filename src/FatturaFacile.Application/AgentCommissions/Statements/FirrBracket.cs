// <copyright file="FirrBracket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// One bracket of the progressive FIRR scale: the rate applies to the yearly commission up to the ceiling of the bracket.
/// </summary>
/// <param name="UpTo">The top of the bracket, or <see langword="null"/> for the last bracket, which has no ceiling.</param>
/// <param name="Rate">The rate, in percent.</param>
public sealed record FirrBracket(decimal? UpTo, decimal Rate)
{
    /// <summary>Reads a bracket of the payload of the parameter "firr_brackets" (Laravel "FiscalParameterResolver::brackets").</summary>
    /// <param name="element">The JSON object with "up_to" and "rate".</param>
    /// <returns>The bracket.</returns>
    public static FirrBracket From(JsonElement element) =>
        new(StatementJson.Property(element, "up_to"), StatementJson.Property(element, "rate") ?? 0m);
}
