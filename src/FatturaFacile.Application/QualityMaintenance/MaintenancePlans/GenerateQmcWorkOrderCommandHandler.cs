// <copyright file="GenerateQmcWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Handles <see cref="GenerateQmcWorkOrderCommand"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="orders">The work orders.</param>
/// <param name="details">The work order details.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="book">The plan book.</param>
/// <param name="workOrders">The work order book.</param>
/// <param name="opener">The opener of work orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateQmcWorkOrderCommandHandler(IRepository<MaintenancePlan> plans, IRepository<MaintenanceWorkOrder> orders, IRepository<QmcWorkOrderDetail> details, IRepository<QmcWorkOrderTask> tasks, QmcPlanBook book, QmcWorkOrderBook workOrders, WorkOrderOpener opener, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateQmcWorkOrderCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(GenerateQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string KindOf(MaintenancePlan plan, QmcPlanExtension? extension)
    {
        if (string.Equals(plan.MaintenanceType, QmcPlantVocabulary.Calibration, StringComparison.Ordinal))
        {
            return QmcPlantVocabulary.Calibration;
        }

        var predictive = string.Equals(extension?.Strategy, QmcPlantVocabulary.Predictive, StringComparison.Ordinal)
            || string.Equals(plan.MaintenanceType, QmcPlantVocabulary.Predictive, StringComparison.Ordinal);
        return predictive ? QmcPlantVocabulary.Predictive : QmcPlantVocabulary.Preventive;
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

        var type = string.Equals(plan.MaintenanceType, QmcPlantVocabulary.Calibration, StringComparison.Ordinal) ? QmcPlantVocabulary.Preventive : plan.MaintenanceType;
        var draft = new WorkOrderDraft(assetId, type, "medium", request.ScheduledDate.Value ?? plan.NextDueDate, planId, TechnicianId: null, "Preventive maintenance: " + plan.Name, plan.EstimatedCost ?? 0m);
        var order = await opener.OpenAsync(draft, cancellationToken).ConfigureAwait(false);
        var extension = await book.ExtensionAsync(planId, cancellationToken).ConfigureAwait(false);
        var detail = new QmcWorkOrderDetail
        {
            WorkOrderId = order.Id,
            Title = plan.Name,
            Kind = KindOf(plan, extension),
            StopsAsset = extension?.LotoRequired ?? false,
        };
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        var position = 0;
        foreach (var item in QmcChecklist.Read(plan.ChecklistJson))
        {
            var task = new QmcWorkOrderTask { WorkOrderId = order.Id, Title = item.Title, IsRequired = item.Required, SortOrder = position++ };
            await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await workOrders.DescribeAsync([order], full: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
