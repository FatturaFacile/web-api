// <copyright file="BulkDedupeKeyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A duplicate key of an entity.</summary>
/// <param name="Code">The code.</param>
/// <param name="LabelKey">The translation key of the name.</param>
/// <param name="Fields">The fields that must match.</param>
public sealed record BulkDedupeKeyDto(string Code, string LabelKey, IReadOnlyList<string> Fields);
