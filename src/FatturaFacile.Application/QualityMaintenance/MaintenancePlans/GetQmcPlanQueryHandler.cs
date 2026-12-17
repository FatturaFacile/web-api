// <copyright file="GetQmcPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Handles <see cref="GetQmcPlanQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="book">The plan book.</param>
public sealed class GetQmcPlanQueryHandler(IRepository<MaintenancePlan> plans, QmcPlanBook book)
    : IRequestHandler<GetQmcPlanQuery, QmcMaintenancePlanDto>
{
    /// <inheritdoc/>
    public Task<QmcMaintenancePlanDto> Handle(GetQmcPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcMaintenancePlanDto> HandleCoreAsync(GetQmcPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.MaintenancePlanNotFound();
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
