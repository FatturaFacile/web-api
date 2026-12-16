// <copyright file="CreateBudgetPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="CreateBudgetPlanCommand"/>.</summary>
/// <param name="store">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateBudgetPlanCommandHandler(BudgetPlanStore store, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateBudgetPlanCommand, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(CreateBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetPlanDto> HandleCoreAsync(CreateBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = new ControllingBudgetPlan();
        BudgetRules.Apply(plan, request);
        await store.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetPlanDto>(plan);
    }
}
