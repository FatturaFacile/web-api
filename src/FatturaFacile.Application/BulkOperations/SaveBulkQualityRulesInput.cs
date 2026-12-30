// <copyright file="SaveBulkQualityRulesInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The request that saves quality rules.</summary>
/// <param name="EntityType">The entity key.</param>
/// <param name="Rules">The rules.</param>
public sealed record SaveBulkQualityRulesInput(string? EntityType, IReadOnlyList<BulkQualityRuleInput>? Rules);
