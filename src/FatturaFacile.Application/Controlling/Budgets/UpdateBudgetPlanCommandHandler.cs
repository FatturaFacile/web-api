// <copyright file="UpdateBudgetPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="UpdateBudgetPlanCommand"/>.</summary>
/// <param name="store">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateBudgetPlanCommandHandler(BudgetPlanStore store, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateBudgetPlanCommand, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(UpdateBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetPlanDto> HandleCoreAsync(UpdateBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(plan.Status, BudgetContract.Draft, StringComparison.Ordinal))
        {
            throw ControllingErrors.BudgetPlanNotDraft();
        }

        BudgetRules.Apply(plan, request);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetPlanDto>(plan);
    }
}
