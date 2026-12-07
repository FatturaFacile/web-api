// <copyright file="BankReconciliationRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// A bank reconciliation rule (Laravel "BankReconciliationRuleResource").
/// </summary>
/// <param name="Id">The rule identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Priority">The priority.</param>
/// <param name="IsActive">Whether the rule is applied.</param>
/// <param name="Direction">The direction the rule applies to.</param>
/// <param name="ExpectedAmount">The expected amount.</param>
/// <param name="AmountTolerance">The tolerance around the expected amount.</param>
/// <param name="MinAmount">The smallest amount.</param>
/// <param name="MaxAmount">The largest amount.</param>
/// <param name="ReferenceContains">The text the reference must contain.</param>
/// <param name="DescriptionContains">The text the description must contain.</param>
/// <param name="CounterpartyIban">The IBAN of the counterpart.</param>
/// <param name="CounterpartyNameContains">The text the name of the counterpart must contain.</param>
/// <param name="Category">The category of the matching lines.</param>
/// <param name="LedgerAccountCode">The ledger account code of the matching lines.</param>
/// <param name="CreatedAt">The creation timestamp.</param>
/// <param name="UpdatedAt">The last update timestamp.</param>
public sealed record BankReconciliationRuleDto(
    Guid Id,
    string Name,
    int Priority,
    bool IsActive,
    string? Direction,
    [property: FixedScaleDecimal(2)] decimal? ExpectedAmount,
    [property: FixedScaleDecimal(2)] decimal AmountTolerance,
    [property: FixedScaleDecimal(2)] decimal? MinAmount,
    [property: FixedScaleDecimal(2)] decimal? MaxAmount,
    string? ReferenceContains,
    string? DescriptionContains,
    string? CounterpartyIban,
    string? CounterpartyNameContains,
    string Category,
    string? LedgerAccountCode,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
