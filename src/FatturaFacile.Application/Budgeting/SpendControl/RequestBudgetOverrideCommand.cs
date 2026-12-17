// <copyright file="RequestBudgetOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Asks to spend beyond the budget.</summary>
public sealed record RequestBudgetOverrideCommand : ICommand<BudgetOverrideDto>, ITransactionalRequest
{
    /// <summary>Gets the scope (default document).</summary>
    public Optional<string?> Scope { get; init; }

    /// <summary>Gets the document type.</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the document.</summary>
    public Optional<Guid?> SourceId { get; init; }

    /// <summary>Gets the document number.</summary>
    public Optional<string?> SourceNumber { get; init; }

    /// <summary>Gets the account.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> RequestedAmount { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the last day of use.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>Gets the date of the spend.</summary>
    public Optional<DateOnly?> Date { get; init; }
}
