// <copyright file="RuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>The fields shared by the creation and the change of a derivation rule (Laravel "DerivationRuleRequest").</summary>
public abstract record RuleFields
{
    /// <summary>Gets the name (up to 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the priority, from 0 to 100000; the lowest number is tried first.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets a value indicating whether the rule is applied.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the first day the rule applies.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day the rule applies.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets the accounting cause to match.</summary>
    public Optional<Guid?> AccountingCauseId { get; init; }

    /// <summary>Gets the journal type to match (up to 40 characters).</summary>
    public Optional<string?> JournalType { get; init; }

    /// <summary>Gets the product to match.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the product category to match.</summary>
    public Optional<Guid?> ProductCategoryId { get; init; }

    /// <summary>Gets the account to match.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the counterparty type to match: customer, supplier or employee.</summary>
    public Optional<string?> CounterpartyType { get; init; }

    /// <summary>Gets the counterparty to match.</summary>
    public Optional<Guid?> CounterpartyId { get; init; }

    /// <summary>Gets the cost center to derive.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the profit center to derive.</summary>
    public Optional<Guid?> ProfitCenterId { get; init; }

    /// <summary>Gets the project to derive.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the product line to derive.</summary>
    public Optional<Guid?> ProductLineId { get; init; }

    /// <summary>Gets the cost element type to derive.</summary>
    public Optional<string?> CostElementType { get; init; }
}
