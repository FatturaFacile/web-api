// <copyright file="ReportGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The aggregate of one group.</summary>
/// <param name="Keys">The values of the groupings, in order.</param>
/// <param name="Values">The values of the measures, by key.</param>
public sealed record ReportGroup(IReadOnlyList<object?> Keys, IReadOnlyDictionary<string, decimal?> Values);
