// <copyright file="BankRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// The fields of a reconciliation rule request (Laravel "StoreReconciliationRuleRequest"); a field that was not sent has no value,
/// so that an update changes only what it names.
/// </summary>
public abstract record BankRuleFields
{
    /// <summary>
    /// Gets the rule being changed, or <see langword="null"/> when a rule is created.
    /// </summary>
    public virtual Guid? RuleId => null;

    /// <summary>
    /// Gets the name (required on creation, at most 120 characters, unique among the rules).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the priority (1 to 100000; the lowest is tried first).
    /// </summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>
    /// Gets a value indicating whether the rule is applied.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the direction the rule applies to ("credit" or "debit").
    /// </summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>
    /// Gets the amount a line must have (greater than zero).
    /// </summary>
    public Optional<decimal?> ExpectedAmount { get; init; }

    /// <summary>
    /// Gets the tolerance around the expected amount (0 to 1000000).
    /// </summary>
    public Optional<decimal?> AmountTolerance { get; init; }

    /// <summary>
    /// Gets the smallest amount a line may have.
    /// </summary>
    public Optional<decimal?> MinAmount { get; init; }

    /// <summary>
    /// Gets the largest amount a line may have (not below the smallest).
    /// </summary>
    public Optional<decimal?> MaxAmount { get; init; }

    /// <summary>
    /// Gets the text the reference of a line must contain (at most 140 characters).
    /// </summary>
    public Optional<string?> ReferenceContains { get; init; }

    /// <summary>
    /// Gets the text the description of a line must contain (at most 140 characters).
    /// </summary>
    public Optional<string?> DescriptionContains { get; init; }

    /// <summary>
    /// Gets the IBAN of the counterpart.
    /// </summary>
    public Optional<string?> CounterpartyIban { get; init; }

    /// <summary>
    /// Gets the text the name of the counterpart must contain (at most 140 characters).
    /// </summary>
    public Optional<string?> CounterpartyNameContains { get; init; }

    /// <summary>
    /// Gets the category the matching lines are filed under (required on creation).
    /// </summary>
    public Optional<string?> Category { get; init; }

    /// <summary>
    /// Gets the code of the ledger account the lines are booked to.
    /// </summary>
    public Optional<string?> LedgerAccountCode { get; init; }
}
