// <copyright file="ToleranceRuleSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The values of a matching tolerance rule.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Scope">The scope (see <see cref="ToleranceScopes"/>).</param>
/// <param name="SupplierId">The supplier of a supplier or named rule.</param>
/// <param name="ItemCategory">The item category of a category or named rule.</param>
/// <param name="MatchType">The kind of matching the rule is limited to, or <see langword="null"/> for both.</param>
/// <param name="Priority">The priority (the lower wins inside a scope).</param>
/// <param name="PriceTolerancePercent">The price tolerance in percent.</param>
/// <param name="PriceToleranceAmount">The price tolerance as an amount.</param>
/// <param name="QuantityTolerancePercent">The quantity tolerance in percent.</param>
/// <param name="QuantityToleranceAmount">The quantity tolerance as a quantity.</param>
/// <param name="Currency">The currency the rule is limited to, or <see langword="null"/>.</param>
/// <param name="IsActive">Whether the rule is applied.</param>
/// <param name="Notes">The notes.</param>
public sealed record ToleranceRuleSettings(
    string Name,
    string Scope,
    Guid? SupplierId,
    string? ItemCategory,
    string? MatchType,
    int Priority,
    decimal PriceTolerancePercent,
    decimal PriceToleranceAmount,
    decimal QuantityTolerancePercent,
    decimal QuantityToleranceAmount,
    string? Currency,
    bool IsActive,
    string? Notes);
