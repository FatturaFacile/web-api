// <copyright file="SpecDimension.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A grouping of a report.</summary>
/// <param name="Key">The dimension.</param>
/// <param name="Granularity">The granularity of a date; <see langword="null"/> otherwise.</param>
public sealed record SpecDimension(string Key, string? Granularity)
{
    /// <summary>Gets the token of the grouping: "key" or "key:granularity".</summary>
    public string Token => Granularity is null ? Key : $"{Key}:{Granularity}";
}
