// <copyright file="GetMaintenancePlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="GetMaintenancePlanQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMaintenancePlanQueryHandler(IRepository<MaintenancePlan> plans, IMapper mapper)
    : IRequestHandler<GetMaintenancePlanQuery, MaintenancePlanDto>
{
    /// <inheritdoc/>
    public Task<MaintenancePlanDto> Handle(GetMaintenancePlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenancePlanDto> HandleCoreAsync(GetMaintenancePlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.MaintenancePlanNotFound();
        return mapper.Map<MaintenancePlanDto>(plan);
    }
}
