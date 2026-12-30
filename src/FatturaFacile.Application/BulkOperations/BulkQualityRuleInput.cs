// <copyright file="BulkQualityRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The requested setting of one rule.</summary>
/// <param name="RuleType">The rule type.</param>
/// <param name="RuleCode">The rule code.</param>
/// <param name="IsEnabled">Whether the rule runs.</param>
/// <param name="Severity">The severity; kept when omitted.</param>
/// <param name="Config">The settings.</param>
public sealed record BulkQualityRuleInput(string? RuleType, string? RuleCode, bool? IsEnabled, string? Severity, JsonElement? Config);
