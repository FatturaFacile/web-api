// <copyright file="PivotLevelEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>One group of one level.</summary>
/// <param name="Row">The row values.</param>
/// <param name="Column">The column values.</param>
/// <param name="Values">The measures.</param>
internal sealed record PivotLevelEntry(IReadOnlyList<string?> Row, IReadOnlyList<string?> Column, IReadOnlyDictionary<string, object?> Values);
