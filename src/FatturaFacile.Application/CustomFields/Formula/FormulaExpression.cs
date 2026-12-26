// <copyright file="FormulaExpression.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>A parsed formula.</summary>
/// <param name="Compute">Computes the raw value against a context.</param>
/// <param name="Variables">The variables it reads, without duplicates, in order of appearance.</param>
public sealed record FormulaExpression(
    Func<IReadOnlyDictionary<string, object?>, object?> Compute,
    IReadOnlyList<string> Variables);
