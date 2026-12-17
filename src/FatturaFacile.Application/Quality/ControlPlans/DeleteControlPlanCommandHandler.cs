// <copyright file="DeleteControlPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="DeleteControlPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteControlPlanCommandHandler(ControlPlanBook book, IRepository<QualityControlPlan> plans, IUnitOfWork unitOfWork) : IRequestHandler<DeleteControlPlanCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteControlPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteControlPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await book.IsUsedAsync(plan.Id, cancellationToken).ConfigureAwait(false))
        {
            throw InspectionErrors.PlanInUse();
        }

        await book.RemoveParametersAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        plans.Remove(plan);
        await book.AuditAsync("QI_CONTROL_PLAN_DELETED", plan, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
