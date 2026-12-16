// <copyright file="GenerateWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="GenerateWorkOrderCommand"/>; a plan has at most one open work order.</summary>
/// <param name="plans">The plans.</param>
/// <param name="orders">The work orders.</param>
/// <param name="opener">The opener of work orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GenerateWorkOrderCommandHandler(
    IRepository<MaintenancePlan> plans,
    IRepository<MaintenanceWorkOrder> orders,
    WorkOrderOpener opener,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<GenerateWorkOrderCommand, MaintenanceWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceWorkOrderDto> Handle(GenerateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenanceWorkOrderDto> HandleCoreAsync(GenerateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(request.PlanId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.MaintenancePlanNotFound();
        if (plan.AssetId is not { } assetId || !plan.IsActive)
        {
            throw AssetManagementErrors.PlanCannotOpenWorkOrder();
        }

        var planId = plan.Id;
        var existing = await orders.ListAsync(o => o.PlanId == planId, cancellationToken).ConfigureAwait(false);
        if (existing.Any(o => MaintenanceStatuses.Open.Contains(o.Status, StringComparer.Ordinal)))
        {
            throw AssetManagementErrors.PlanHasOpenWorkOrder(plan.PlanCode);
        }

        var type = string.Equals(plan.MaintenanceType, "calibration", StringComparison.Ordinal) ? "preventive" : plan.MaintenanceType;
        var draft = new WorkOrderDraft(
            assetId,
            type,
            "medium",
            request.ScheduledDate.Value ?? plan.NextDueDate,
            plan.Id,
            TechnicianId: null,
            "Preventive maintenance: " + plan.Name,
            plan.EstimatedCost ?? 0m);
        var order = await opener.OpenAsync(draft, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenanceWorkOrderDto>(order);
    }
}
