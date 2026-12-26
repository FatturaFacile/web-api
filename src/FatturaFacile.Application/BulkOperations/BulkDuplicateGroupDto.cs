// <copyright file="BulkDuplicateGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Records that share a duplicate key, side by side.</summary>
/// <param name="KeyCode">The key.</param>
/// <param name="KeyValue">The shared value.</param>
/// <param name="Records">The values of each record, with "id" and "updated_at".</param>
public sealed record BulkDuplicateGroupDto(string KeyCode, string KeyValue, IReadOnlyList<IReadOnlyDictionary<string, string?>> Records);
