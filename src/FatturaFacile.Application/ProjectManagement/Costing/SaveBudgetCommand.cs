// <copyright file="SaveBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Saves a budget revision as draft.</summary>
public sealed record SaveBudgetCommand : ICommand<BudgetDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the revenue budget.</summary>
    public Optional<decimal?> TotalRevenueBudget { get; init; }

    /// <summary>Gets the labour budget.</summary>
    public Optional<decimal?> LabourBudget { get; init; }

    /// <summary>Gets the material budget.</summary>
    public Optional<decimal?> MaterialBudget { get; init; }

    /// <summary>Gets the supplier budget.</summary>
    public Optional<decimal?> SupplierBudget { get; init; }

    /// <summary>Gets the fleet budget.</summary>
    public Optional<decimal?> FleetBudget { get; init; }

    /// <summary>Gets the expense budget.</summary>
    public Optional<decimal?> ExpenseBudget { get; init; }

    /// <summary>Gets the contingency.</summary>
    public Optional<decimal?> ContingencyBudget { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> RevisionReason { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<BudgetLineInput> Lines { get; init; } = [];
}
