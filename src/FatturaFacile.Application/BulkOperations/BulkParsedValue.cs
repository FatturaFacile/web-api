// <copyright file="BulkParsedValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The outcome of parsing one cell.</summary>
/// <param name="Value">The canonical invariant text of the value.</param>
/// <param name="Error">The error code when the cell is refused.</param>
/// <param name="Parameters">The parameters of the error text.</param>
public sealed record BulkParsedValue(string? Value, string? Error = null, IReadOnlyDictionary<string, string>? Parameters = null);
