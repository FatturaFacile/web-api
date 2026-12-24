// <copyright file="TaxCodeData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A VAT code with its texts and rate intervals.</summary>
/// <param name="Code">The code string.</param>
/// <param name="Country">The jurisdiction.</param>
/// <param name="Category">The category.</param>
/// <param name="SortOrder">The preference.</param>
/// <param name="Names">The names by language.</param>
/// <param name="Wordings">The invoice wordings by language.</param>
/// <param name="Intervals">The rate intervals by first day.</param>
public sealed record TaxCodeData(
    string Code,
    string Country,
    string Category,
    int SortOrder,
    IReadOnlyDictionary<string, string> Names,
    IReadOnlyDictionary<string, string> Wordings,
    IReadOnlyList<TaxEngineVatRateInterval> Intervals)
{
    /// <summary>Gets the name in a language, falling back to English and the code.</summary>
    /// <param name="language">The language.</param>
    /// <returns>The name.</returns>
    public string Name(string language) => TaxTexts.Pick(Names, language) ?? Code;

    /// <summary>Gets the interval in force on a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The interval, or <see langword="null"/>.</returns>
    public TaxEngineVatRateInterval? IntervalAt(DateOnly day) => Intervals.FirstOrDefault(i => i.ValidFrom <= day && (i.ValidTo is null || i.ValidTo >= day));
}
