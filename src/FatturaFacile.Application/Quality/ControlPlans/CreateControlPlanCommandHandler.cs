// <copyright file="CreateControlPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="CreateControlPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateControlPlanCommandHandler(ControlPlanBook book, IRepository<QualityControlPlan> plans, IUnitOfWork unitOfWork) : IRequestHandler<CreateControlPlanCommand, ControlPlanDto>
{
    /// <inheritdoc />
    public Task<ControlPlanDto> Handle(CreateControlPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ControlPlanDto> HandleCoreAsync(CreateControlPlanCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Value!;
        if (await plans.AnyAsync(x => x.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw InspectionErrors.PlanCodeTaken();
        }

        var plan = new QualityControlPlan { Code = code };
        plan.EnsureIdentity();
        await book.ApplyAsync(plan, request, cancellationToken).ConfigureAwait(false);
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        var lines = await book.AddParametersAsync(plan, request.Parameters.Value ?? [], cancellationToken).ConfigureAwait(false);
        await book.AuditAsync("QI_CONTROL_PLAN_CREATED", plan, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(plan, lines);
    }
}
