// <copyright file="BulkChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>What an update changed.</summary>
/// <param name="Before">The values before by column.</param>
/// <param name="After">The values written by column.</param>
public sealed record BulkChange(IReadOnlyDictionary<string, string?> Before, IReadOnlyDictionary<string, string?> After);
