// <copyright file="BulkRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A stored record as the bulk engine sees it.</summary>
/// <param name="Id">The record.</param>
/// <param name="Values">The values by column.</param>
/// <param name="UpdatedAt">When the record last changed.</param>
public sealed record BulkRecord(Guid Id, IReadOnlyDictionary<string, string?> Values, DateTime? UpdatedAt = null);
