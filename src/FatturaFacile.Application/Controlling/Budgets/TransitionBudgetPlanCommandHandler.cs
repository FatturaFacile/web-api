// <copyright file="TransitionBudgetPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="TransitionBudgetPlanCommand"/>; approving and locking are reserved to the approvers.</summary>
/// <param name="store">The plans.</param>
/// <param name="access">The approval rights.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TransitionBudgetPlanCommandHandler(
    BudgetPlanStore store,
    BudgetApprovalAccess access,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<TransitionBudgetPlanCommand, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(TransitionBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetPlanDto> HandleCoreAsync(TransitionBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var from = request.Target switch
        {
            BudgetContract.Submitted => BudgetContract.Draft,
            BudgetContract.Approved => BudgetContract.Submitted,
            BudgetContract.Locked => BudgetContract.Approved,
            _ => throw new ArgumentOutOfRangeException(nameof(request), request.Target, "Unknown target status."),
        };
        if (!string.Equals(request.Target, BudgetContract.Submitted, StringComparison.Ordinal))
        {
            await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(plan.Status, from, StringComparison.Ordinal))
        {
            throw ControllingErrors.BudgetPlanTransition(from, request.Target);
        }

        plan.Status = request.Target;
        if (string.Equals(request.Target, BudgetContract.Approved, StringComparison.Ordinal))
        {
            plan.ApprovedBy = currentUser.UserId;
            plan.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetPlanDto>(plan);
    }
}
