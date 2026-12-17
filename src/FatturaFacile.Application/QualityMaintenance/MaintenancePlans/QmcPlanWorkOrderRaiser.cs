// <copyright file="QmcPlanWorkOrderRaiser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Opens the work order of a maintenance plan with its quality data and checklist; the caller saves.</summary>
/// <param name="details">The work order details.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="book">The plan book.</param>
/// <param name="opener">The opener of work orders.</param>
public sealed class QmcPlanWorkOrderRaiser(IRepository<QmcWorkOrderDetail> details, IRepository<QmcWorkOrderTask> tasks, QmcPlanBook book, WorkOrderOpener opener)
{
    /// <summary>Opens the work order of a plan that belongs to an asset.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="scheduledDate">The day, or the next due date of the plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The work order.</returns>
    public Task<MaintenanceWorkOrder> OpenAsync(MaintenancePlan plan, DateOnly? scheduledDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return OpenCoreAsync(plan, scheduledDate, cancellationToken);
    }

    /// <summary>Copies the checklist of a plan into the tasks of a work order.</summary>
    /// <param name="workOrderId">The work order.</param>
    /// <param name="checklistJson">The checklist of the plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public async Task AddChecklistAsync(Guid workOrderId, string? checklistJson, CancellationToken cancellationToken)
    {
        var position = 0;
        foreach (var item in QmcChecklist.Read(checklistJson))
        {
            var task = new QmcWorkOrderTask { WorkOrderId = workOrderId, Title = item.Title, IsRequired = item.Required, SortOrder = position++ };
            await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        }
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

    private async Task<MaintenanceWorkOrder> OpenCoreAsync(MaintenancePlan plan, DateOnly? scheduledDate, CancellationToken cancellationToken)
    {
        var type = string.Equals(plan.MaintenanceType, QmcPlantVocabulary.Calibration, StringComparison.Ordinal) ? QmcPlantVocabulary.Preventive : plan.MaintenanceType;
        var draft = new WorkOrderDraft(plan.AssetId!.Value, type, "medium", scheduledDate ?? plan.NextDueDate, plan.Id, TechnicianId: null, "Preventive maintenance: " + plan.Name, plan.EstimatedCost ?? 0m);
        var order = await opener.OpenAsync(draft, cancellationToken).ConfigureAwait(false);
        var extension = await book.ExtensionAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        var detail = new QmcWorkOrderDetail
        {
            WorkOrderId = order.Id,
            Title = plan.Name,
            Kind = KindOf(plan, extension),
            StopsAsset = extension?.LotoRequired ?? false,
        };
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        await AddChecklistAsync(order.Id, plan.ChecklistJson, cancellationToken).ConfigureAwait(false);
        return order;
    }
}
