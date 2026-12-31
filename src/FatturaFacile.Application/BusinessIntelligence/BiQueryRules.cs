// <copyright file="BiQueryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The rules shared by saved queries and explorer requests.</summary>
public static class BiQueryRules
{
    /// <summary>A specification must be an object.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The options of the rule.</returns>
    public static IRuleBuilderOptions<T, JsonElement?> IsSpec<T>(this IRuleBuilder<T, JsonElement?> rule) =>
        rule.Must(s => s is { ValueKind: JsonValueKind.Object }).WithMessage("The spec field is required and must be an object.");

    /// <summary>At most eight calculated measures, each a short key.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The options of the rule.</returns>
    public static IRuleBuilderOptions<T, IReadOnlyList<string>?> AreMeasureKeys<T>(this IRuleBuilder<T, IReadOnlyList<string>?> rule) =>
        rule.Must(k => k is null || (k.Count <= BiMeasureRules.MaxPerQuery && k.All(key => key.Length <= 41)))
            .WithMessage("Choose at most 8 calculated measures.");

    /// <summary>A selectable visibility.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it can be chosen.</returns>
    public static bool IsVisibility(string? value) => value is not null && BiVocabulary.SelectableVisibilities.Contains(value, StringComparer.Ordinal);

    /// <summary>No schedule or a known one.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it is accepted.</returns>
    public static bool IsFrequency(string? value) => value is null || BiMeasureRules.SnapshotFrequencies.Contains(value, StringComparer.Ordinal);
}
