// <copyright file="BudgetSpendRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>A spend rule.</summary>
public sealed record BudgetSpendRuleDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the account.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the mode.</summary>
    public string Mode { get; init; } = string.Empty;

    /// <summary>Gets the threshold.</summary>
    public string ThresholdPercent { get; init; } = string.Empty;

    /// <summary>Gets the document types.</summary>
    public IReadOnlyList<string> DocumentTypes { get; init; } = [];

    /// <summary>Gets the stages.</summary>
    public IReadOnlyList<string> Stages { get; init; } = [];

    /// <summary>Gets a value indicating whether scopes without budget are controlled.</summary>
    public bool EnforceWithoutBudget { get; init; }

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets a value indicating whether the rule applies.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets when it was changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
