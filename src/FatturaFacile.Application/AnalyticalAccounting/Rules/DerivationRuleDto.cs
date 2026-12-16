// <copyright file="DerivationRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>A derivation rule (Laravel "DerivationRuleResource").</summary>
public sealed record DerivationRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets a value indicating whether the rule is applied.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the first day the rule applies.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day the rule applies.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets the accounting cause to match.</summary>
    public Guid? AccountingCauseId { get; init; }

    /// <summary>Gets the journal type to match.</summary>
    public string? JournalType { get; init; }

    /// <summary>Gets the product to match.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the product category to match.</summary>
    public Guid? ProductCategoryId { get; init; }

    /// <summary>Gets the account to match.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the counterparty type to match.</summary>
    public string? CounterpartyType { get; init; }

    /// <summary>Gets the counterparty to match.</summary>
    public Guid? CounterpartyId { get; init; }

    /// <summary>Gets the cost center to derive.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the profit center to derive.</summary>
    public Guid? ProfitCenterId { get; init; }

    /// <summary>Gets the project to derive.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the product line to derive.</summary>
    public Guid? ProductLineId { get; init; }

    /// <summary>Gets the cost element type to derive.</summary>
    public string? CostElementType { get; init; }
}
