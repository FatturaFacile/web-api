// <copyright file="BiFormulas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>
/// The formulas of the calculated measures. They are parsed into a tree of numbers, the four operations and a few allowed
/// functions over the base measures of a dataset; nothing is ever compiled or evaluated as code.
/// </summary>
public static class BiFormulas
{
    /// <summary>Gets the base measures a formula names, or <see langword="null"/> when it cannot be parsed.</summary>
    /// <param name="formula">The formula.</param>
    /// <returns>The distinct references.</returns>
    public static IReadOnlyList<string>? References(string formula)
    {
        ArgumentNullException.ThrowIfNull(formula);
        try
        {
            return [.. FormulaParser.References(FormulaParser.Parse(formula)).Distinct(StringComparer.Ordinal)];
        }
        catch (FormatException)
        {
            return null;
        }
    }

    /// <summary>Tells whether every measure of a formula belongs to the dataset as the caller sees it.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="dataset">The dataset.</param>
    /// <returns><see langword="true"/> when the formula can be calculated.</returns>
    public static bool IsReadable(string formula, SemanticDataset dataset)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        return References(formula) is { Count: > 0 } references && references.All(r => dataset.Measure(r) is not null);
    }

    /// <summary>Checks a formula against a dataset.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="dataset">The dataset as the caller sees it.</param>
    /// <exception cref="FieldRuleViolationException">The formula is invalid or names an unknown measure.</exception>
    public static void Validate(string formula, SemanticDataset dataset)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        if (References(formula) is not { Count: > 0 } references)
        {
            throw BiErrors.FormulaInvalid();
        }

        if (references.Any(r => dataset.Measure(r) is null))
        {
            throw BiErrors.FormulaUnknownMeasure();
        }
    }
}
