// <copyright file="ListBudgetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Common;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Handles <see cref="ListBudgetsQuery"/>.
/// </summary>
/// <param name="catalogue">The budgets.</param>
/// <param name="calculator">The consumption calculator.</param>
/// <param name="clock">The clock.</param>
public sealed class ListBudgetsQueryHandler(BudgetCatalogue catalogue, BudgetUsageCalculator calculator, IDateTimeProvider clock)
    : IRequestHandler<ListBudgetsQuery, IReadOnlyList<BudgetDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BudgetDto>> Handle(ListBudgetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BudgetDto>> HandleCoreAsync(ListBudgetsQuery request, CancellationToken cancellationToken)
    {
        var budgets = await catalogue.AllAsync(cancellationToken).ConfigureAwait(false);
        return await calculator.PresentAsync(budgets, AiGovernanceDefaults.ResolvePeriod(request.Period, clock.UtcNow), cancellationToken).ConfigureAwait(false);
    }
}
