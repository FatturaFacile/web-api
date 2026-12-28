// <copyright file="BulkDuplicateKeyCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The duplicates of one key.</summary>
/// <param name="KeyCode">The key.</param>
/// <param name="Groups">The number of groups.</param>
/// <param name="Records">The number of records in them.</param>
public sealed record BulkDuplicateKeyCountDto(string KeyCode, int Groups, int Records);
