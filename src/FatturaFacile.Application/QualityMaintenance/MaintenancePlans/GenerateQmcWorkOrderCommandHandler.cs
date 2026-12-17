// <copyright file="GenerateQmcWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Handles <see cref="GenerateQmcWorkOrderCommand"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="orders">The work orders.</param>
/// <param name="raiser">The opener of plan work orders.</param>
/// <param name="workOrders">The work order book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateQmcWorkOrderCommandHandler(IRepository<MaintenancePlan> plans, IRepository<MaintenanceWorkOrder> orders, QmcPlanWorkOrderRaiser raiser, QmcWorkOrderBook workOrders, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateQmcWorkOrderCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(GenerateQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(GenerateQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.MaintenancePlanNotFound();
        if (plan.AssetId is not { } assetId || !plan.IsActive)
        {
            throw QmcErrors.PlanInactive();
        }

        var planId = plan.Id;
        var existing = await orders.ListAsync(x => x.PlanId == planId, cancellationToken).ConfigureAwait(false);
        if (existing.Any(x => MaintenanceStatuses.Open.Contains(x.Status, StringComparer.Ordinal)))
        {
            throw AssetManagementErrors.PlanHasOpenWorkOrder(plan.PlanCode);
        }

        var order = await raiser.OpenAsync(plan, request.ScheduledDate.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await workOrders.DescribeAsync([order], full: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
