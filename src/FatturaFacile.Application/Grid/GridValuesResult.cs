// <copyright file="GridValuesResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// The distinct values of a grid column, for the filter lists and the group headers.
/// </summary>
/// <param name="Column">The column.</param>
/// <param name="Values">The values, empty cells last, at most <see cref="GridRequest.ValuesLimit"/>.</param>
/// <param name="Truncated">Whether more values exist than returned.</param>
public sealed record GridValuesResult(string Column, IReadOnlyList<GridValue> Values, bool Truncated);
