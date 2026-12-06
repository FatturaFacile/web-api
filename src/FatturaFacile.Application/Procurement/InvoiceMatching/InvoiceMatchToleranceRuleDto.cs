// <copyright file="InvoiceMatchToleranceRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// A tolerance rule of the invoice matching (Laravel "InvoiceMatchToleranceRuleResource").
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="Name">The name.</param>
/// <param name="Scope">The scope.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="ItemCategory">The item category.</param>
/// <param name="MatchType">The kind of matching the rule is limited to.</param>
/// <param name="Priority">The priority.</param>
/// <param name="PriceTolerancePercent">The price tolerance in percent.</param>
/// <param name="PriceToleranceAmount">The price tolerance as an amount.</param>
/// <param name="QuantityTolerancePercent">The quantity tolerance in percent.</param>
/// <param name="QuantityToleranceAmount">The quantity tolerance.</param>
/// <param name="Currency">The currency.</param>
/// <param name="IsActive">Whether the rule is applied.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">When the rule was created.</param>
public sealed record InvoiceMatchToleranceRuleDto(
    Guid Id,
    string Name,
    string Scope,
    Guid? SupplierId,
    string? ItemCategory,
    string? MatchType,
    int Priority,
    [property: FixedScaleDecimal(2)] decimal PriceTolerancePercent,
    [property: FixedScaleDecimal(2)] decimal PriceToleranceAmount,
    [property: FixedScaleDecimal(2)] decimal QuantityTolerancePercent,
    [property: FixedScaleDecimal(4)] decimal QuantityToleranceAmount,
    string? Currency,
    bool IsActive,
    string? Notes,
    DateTime? CreatedAt);
