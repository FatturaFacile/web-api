// <copyright file="CostClassificationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>A rule that classifies the cost lines it matches.</summary>
/// <param name="Match">The values to match, keyed by <see cref="TransferPricingVocabulary.RuleMatchKeys"/>.</param>
/// <param name="Classification">The classification of the matched lines.</param>
public sealed record CostClassificationRule(IReadOnlyDictionary<string, string> Match, string Classification);
