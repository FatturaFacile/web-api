// <copyright file="ClassificationRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A cost classification rule.</summary>
/// <param name="Match">The values to match; only the keys that are set are present.</param>
/// <param name="Classification">The classification.</param>
public sealed record ClassificationRuleDto(IReadOnlyDictionary<string, string> Match, string Classification);
