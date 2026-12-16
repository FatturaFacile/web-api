// <copyright file="GenerateRollingForecastCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Creates the rolling forecast of a plan: actuals up to the cutoff month, projection after it.</summary>
public sealed record GenerateRollingForecastCommand : ICommand<BudgetPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the budget.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the last closed month.</summary>
    public Optional<int?> CutoffMonth { get; init; }

    /// <summary>Gets the projection method: run_rate (default) or budget.</summary>
    public Optional<string?> Method { get; init; }

    /// <summary>Gets the code; built from the budget code and the cutoff when absent.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the amounts chosen by the planner, by budget line and month.</summary>
    public IReadOnlyDictionary<Guid, IReadOnlyDictionary<int, decimal>> Overrides { get; init; } = new Dictionary<Guid, IReadOnlyDictionary<int, decimal>>();
}
