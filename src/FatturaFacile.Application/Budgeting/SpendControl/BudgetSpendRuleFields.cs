// <copyright file="BudgetSpendRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>The fields of a spend rule payload.</summary>
public abstract record BudgetSpendRuleFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the account.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the mode.</summary>
    public Optional<string?> Mode { get; init; }

    /// <summary>Gets the threshold.</summary>
    public Optional<decimal?> ThresholdPercent { get; init; }

    /// <summary>Gets the document types.</summary>
    public Optional<IReadOnlyList<string>?> DocumentTypes { get; init; }

    /// <summary>Gets the stages.</summary>
    public Optional<IReadOnlyList<string>?> Stages { get; init; }

    /// <summary>Gets whether scopes without budget are controlled.</summary>
    public Optional<bool?> EnforceWithoutBudget { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets whether the rule applies.</summary>
    public Optional<bool?> IsActive { get; init; }
}
