// <copyright file="BulkSheetRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>One non-empty row of a file.</summary>
/// <param name="Number">The row number in the file.</param>
/// <param name="Cells">The cells.</param>
public sealed record BulkSheetRow(int Number, IReadOnlyList<string> Cells);
