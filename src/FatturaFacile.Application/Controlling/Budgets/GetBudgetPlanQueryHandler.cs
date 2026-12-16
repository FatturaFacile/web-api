// <copyright file="GetBudgetPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="GetBudgetPlanQuery"/>.</summary>
/// <param name="store">The plans.</param>
public sealed class GetBudgetPlanQueryHandler(BudgetPlanStore store) : IRequestHandler<GetBudgetPlanQuery, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(GetBudgetPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetPlanDto> HandleCoreAsync(GetBudgetPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await store.DetailAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
