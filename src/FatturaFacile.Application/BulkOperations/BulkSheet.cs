// <copyright file="BulkSheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The header and data rows of a file.</summary>
/// <param name="Headers">The column headers.</param>
/// <param name="Rows">The data rows.</param>
public sealed record BulkSheet(IReadOnlyList<string> Headers, IReadOnlyList<BulkSheetRow> Rows);
