// <copyright file="KpiTable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>The table behind an indicator.</summary>
/// <param name="Columns">The column names.</param>
/// <param name="Rows">The rows, cells in the order of the columns.</param>
public sealed record KpiTable(IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<object?>> Rows);
