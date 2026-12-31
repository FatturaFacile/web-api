// <copyright file="BulkQualityRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A quality rule of an entity.</summary>
/// <param name="EntityType">The entity key.</param>
/// <param name="RuleType">The rule type.</param>
/// <param name="RuleCode">The rule code.</param>
/// <param name="IsEnabled">Whether the rule runs.</param>
/// <param name="Severity">The severity.</param>
/// <param name="Config">The settings.</param>
public sealed record BulkQualityRuleDto(string EntityType, string RuleType, string RuleCode, bool IsEnabled, string Severity, JsonElement? Config);
