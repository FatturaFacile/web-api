// <copyright file="GetSensitivityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>Simulates the effect of shocks on foreign currencies on the margin. The values are the text of the query string, checked by the validator.</summary>
public sealed record GetSensitivityQuery : IQuery<SensitivityDto>
{
    /// <summary>Gets the day to compute for; today when absent.</summary>
    public string? AsOf { get; init; }

    /// <summary>Gets the months after the first one, 1 to 36; 12 when absent.</summary>
    public string? HorizonMonths { get; init; }

    /// <summary>Gets the shocks in percent by currency, from -90 to 300.</summary>
    public IReadOnlyDictionary<string, string> Shocks { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
