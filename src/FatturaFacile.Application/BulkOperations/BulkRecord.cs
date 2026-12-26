// <copyright file="BulkRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>An existing record of an entity.</summary>
/// <param name="Id">The id.</param>
/// <param name="Values">The values by column.</param>
public sealed record BulkRecord(Guid Id, IReadOnlyDictionary<string, string?> Values);
