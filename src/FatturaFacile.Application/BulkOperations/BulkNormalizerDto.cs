// <copyright file="BulkNormalizerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A normalizer and the field types it applies to.</summary>
/// <param name="Code">The code.</param>
/// <param name="AppliesTo">The field types.</param>
public sealed record BulkNormalizerDto(string Code, IReadOnlyList<string> AppliesTo);
