// <copyright file="UpdateControlPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="UpdateControlPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateControlPlanCommandHandler(ControlPlanBook book, IRepository<QualityControlPlan> plans, IUnitOfWork unitOfWork) : IRequestHandler<UpdateControlPlanCommand, ControlPlanDto>
{
    /// <inheritdoc />
    public Task<ControlPlanDto> Handle(UpdateControlPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ControlPlanDto> HandleCoreAsync(UpdateControlPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await book.ApplyAsync(plan, request, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<QualityCheckParameter> lines;
        if (request.Parameters.HasValue)
        {
            if (await book.IsUsedAsync(plan.Id, cancellationToken).ConfigureAwait(false))
            {
                throw InspectionErrors.PlanParametersLocked();
            }

            await book.RemoveParametersAsync(plan.Id, cancellationToken).ConfigureAwait(false);
            lines = await book.AddParametersAsync(plan, request.Parameters.Value ?? [], cancellationToken).ConfigureAwait(false);
        }
        else
        {
            lines = await book.ParametersAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        }

        plans.Update(plan);
        await book.AuditAsync("QI_CONTROL_PLAN_UPDATED", plan, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(plan, lines);
    }
}
