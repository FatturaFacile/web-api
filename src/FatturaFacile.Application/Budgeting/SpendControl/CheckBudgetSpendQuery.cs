// <copyright file="CheckBudgetSpendQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Would a spend pass the spend lock? Nothing is recorded.</summary>
public sealed record CheckBudgetSpendQuery : IQuery<BudgetSpendDecisionDto>
{
    /// <summary>Gets the document type.</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the stage.</summary>
    public Optional<string?> Stage { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the account.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the date.</summary>
    public Optional<DateOnly?> Date { get; init; }
}
