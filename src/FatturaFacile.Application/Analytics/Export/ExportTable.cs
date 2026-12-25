// <copyright file="ExportTable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>The flat table every format understands.</summary>
/// <param name="Columns">The columns.</param>
/// <param name="Rows">The rows.</param>
/// <param name="Truncated">Whether the row limit cut it.</param>
public sealed record ExportTable(
    IReadOnlyList<ExportColumn> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows,
    bool Truncated);
