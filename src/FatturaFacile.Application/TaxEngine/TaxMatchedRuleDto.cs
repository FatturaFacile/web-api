// <copyright file="TaxMatchedRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The rule that decided the treatment.</summary>
/// <param name="Id">The rule.</param>
/// <param name="Key">The key.</param>
/// <param name="PriorityOrder">The order.</param>
/// <param name="Name">The name.</param>
/// <param name="Explanation">Why it applies.</param>
/// <param name="Regime">The regime.</param>
public sealed record TaxMatchedRuleDto(
    Guid Id,
    string Key,
    int PriorityOrder,
    string Name,
    string Explanation,
    string Regime);
