// <copyright file="BankRuleDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// The editable content of a <see cref="BankReconciliationRule"/>: when it applies and where the line is filed.
/// </summary>
public sealed record BankRuleDefinition
{
    /// <summary>
    /// Gets the name of the rule, unique among the rules of the company.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the category the matching lines are filed under.
    /// </summary>
    public required string Category { get; init; }

    /// <summary>
    /// Gets the priority: the rule with the lowest number is tried first.
    /// </summary>
    public int Priority { get; init; } = BankReconciliationRule.DefaultPriority;

    /// <summary>
    /// Gets a value indicating whether the rule is applied.
    /// </summary>
    public bool IsActive { get; init; } = true;

    /// <summary>
    /// Gets the direction the rule applies to, or <see langword="null"/> for both.
    /// </summary>
    public string? Direction { get; init; }

    /// <summary>
    /// Gets the amount a line must have (within the tolerance), if the rule names one.
    /// </summary>
    public decimal? ExpectedAmount { get; init; }

    /// <summary>
    /// Gets the tolerance around the expected amount.
    /// </summary>
    public decimal AmountTolerance { get; init; }

    /// <summary>
    /// Gets the smallest amount a line may have, if the rule names one.
    /// </summary>
    public decimal? MinAmount { get; init; }

    /// <summary>
    /// Gets the largest amount a line may have, if the rule names one.
    /// </summary>
    public decimal? MaxAmount { get; init; }

    /// <summary>
    /// Gets the text the reference of a line must contain.
    /// </summary>
    public string? ReferenceContains { get; init; }

    /// <summary>
    /// Gets the text the description of a line must contain.
    /// </summary>
    public string? DescriptionContains { get; init; }

    /// <summary>
    /// Gets the IBAN of the counterpart.
    /// </summary>
    public string? CounterpartyIban { get; init; }

    /// <summary>
    /// Gets the text the name of the counterpart must contain.
    /// </summary>
    public string? CounterpartyNameContains { get; init; }

    /// <summary>
    /// Gets the code of the ledger account the lines are booked to.
    /// </summary>
    public string? LedgerAccountCode { get; init; }
}
