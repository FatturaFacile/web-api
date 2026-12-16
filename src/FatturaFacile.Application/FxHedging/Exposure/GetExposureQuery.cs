// <copyright file="GetExposureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>Computes the monthly net exposure against the active hedges. The values are the text of the query string, checked by the validator.</summary>
public sealed record GetExposureQuery : IQuery<ExposureDto>
{
    /// <summary>Gets the day to compute for; today when absent.</summary>
    public string? AsOf { get; init; }

    /// <summary>Gets the months after the first one, 1 to 36; 12 when absent.</summary>
    public string? HorizonMonths { get; init; }

    /// <summary>Gets the currencies to show even without a movement.</summary>
    public IReadOnlyList<string> Currencies { get; init; } = [];
}
