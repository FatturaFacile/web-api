// <copyright file="SpecFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>One checked condition, or a group of conditions when <paramref name="Children"/> is set.</summary>
/// <param name="Field">The field.</param>
/// <param name="Operator">The operator.</param>
/// <param name="Values">The values: none, one or a list.</param>
/// <param name="Logic">"and" or "or" of a group.</param>
/// <param name="Children">The conditions of a group.</param>
public sealed record SpecFilter(
    string Field,
    string Operator,
    IReadOnlyList<string> Values,
    string? Logic = null,
    IReadOnlyList<SpecFilter>? Children = null);
