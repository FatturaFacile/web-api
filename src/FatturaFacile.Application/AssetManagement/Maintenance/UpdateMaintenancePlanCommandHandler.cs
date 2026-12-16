// <copyright file="UpdateMaintenancePlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="UpdateMaintenancePlanCommand"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="writer">The plan writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateMaintenancePlanCommandHandler(IRepository<MaintenancePlan> plans, MaintenancePlanWriter writer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateMaintenancePlanCommand, MaintenancePlanDto>
{
    /// <inheritdoc/>
    public Task<MaintenancePlanDto> Handle(UpdateMaintenancePlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenancePlanDto> HandleCoreAsync(UpdateMaintenancePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.MaintenancePlanNotFound();
        await writer.FillAsync(plan, request, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(request.PlanCode.Value))
        {
            plan.PlanCode = request.PlanCode.Value;
        }

        plan.IsActive = request.IsActive.Value ?? plan.IsActive;
        plans.Update(plan);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenancePlanDto>(plan);
    }
}
