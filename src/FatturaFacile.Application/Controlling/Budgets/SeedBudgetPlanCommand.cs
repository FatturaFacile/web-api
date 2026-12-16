// <copyright file="SeedBudgetPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Creates a budget from the ledger actuals of the previous year, with their seasonality.</summary>
public sealed record SeedBudgetPlanCommand : ICommand<BudgetPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the fiscal year of the new budget.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the uplift percentage (-100 to 1000).</summary>
    public Optional<decimal?> UpliftPercent { get; init; }
}
