// <copyright file="SetBudgetCapCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiOrchestrator.Budget;

/// <summary>
/// Sets the monthly AI budget of the company on the policy of every capability (Laravel "SetTenantAiBudgetCapCommand").
/// </summary>
public sealed record SetBudgetCapCommand : ICommand<IReadOnlyList<RoutingPolicyDto>>, ITransactionalRequest
{
    /// <summary>Gets the monthly budget; it must be present, <see langword="null"/> removes the cap.</summary>
    public Optional<decimal?> MonthlyTokenBudgetCapAmount { get; init; }

    /// <summary>Gets the currency of the budget (required).</summary>
    public Optional<string?> BudgetCurrency { get; init; }

    /// <summary>Gets a value indicating whether a spent budget degrades to a local model (default true).</summary>
    public Optional<bool?> DegradeToLocalOnBudgetExceeded { get; init; }
}
