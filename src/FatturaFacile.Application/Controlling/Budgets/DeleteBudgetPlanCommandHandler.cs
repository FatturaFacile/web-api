// <copyright file="DeleteBudgetPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="DeleteBudgetPlanCommand"/>.</summary>
/// <param name="store">The plans.</param>
/// <param name="plans">The repository of the plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBudgetPlanCommandHandler(BudgetPlanStore store, IRepository<ControllingBudgetPlan> plans, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBudgetPlanCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(plan.Status, BudgetContract.Approved, StringComparison.Ordinal) || string.Equals(plan.Status, BudgetContract.Locked, StringComparison.Ordinal))
        {
            throw ControllingErrors.BudgetPlanNotDeletable();
        }

        plans.Remove(plan);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
