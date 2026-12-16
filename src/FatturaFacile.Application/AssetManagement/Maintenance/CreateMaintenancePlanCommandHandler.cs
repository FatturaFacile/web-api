// <copyright file="CreateMaintenancePlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="CreateMaintenancePlanCommand"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="writer">The plan writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateMaintenancePlanCommandHandler(IRepository<MaintenancePlan> plans, MaintenancePlanWriter writer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateMaintenancePlanCommand, MaintenancePlanDto>
{
    /// <inheritdoc/>
    public Task<MaintenancePlanDto> Handle(CreateMaintenancePlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenancePlanDto> HandleCoreAsync(CreateMaintenancePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = new MaintenancePlan
        {
            PlanCode = string.IsNullOrWhiteSpace(request.PlanCode.Value) ? AssetNumbering.Random("MPLAN") : request.PlanCode.Value,
        };
        await writer.FillAsync(plan, request, cancellationToken).ConfigureAwait(false);
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenancePlanDto>(plan);
    }
}
