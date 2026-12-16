// <copyright file="CloneBudgetPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Copies a plan and its lines, scaled by an uplift percentage.</summary>
public sealed record CloneBudgetPlanCommand : ICommand<BudgetPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan to copy.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code of the copy.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name of the copy.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the uplift percentage (-100 to 1000).</summary>
    public Optional<decimal?> UpliftPercent { get; init; }

    /// <summary>Gets the type of the copy; the type of the source when absent.</summary>
    public Optional<string?> PlanType { get; init; }
}
