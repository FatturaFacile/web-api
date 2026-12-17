// <copyright file="CreateQmcWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="CreateQmcWorkOrderCommand"/>.</summary>
/// <param name="plans">The maintenance plans.</param>
/// <param name="details">The work order details.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="desk">The work order desk.</param>
/// <param name="opener">The opener of work orders.</param>
/// <param name="plantStatus">The status keeper of the plants.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateQmcWorkOrderCommandHandler(IRepository<MaintenancePlan> plans, IRepository<QmcWorkOrderDetail> details, IRepository<QmcWorkOrderTask> tasks, QmcWorkOrderDesk desk, WorkOrderOpener opener, PlantStatusRefresher plantStatus, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateQmcWorkOrderCommand, QmcWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<QmcWorkOrderDto> Handle(CreateQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static QmcWorkOrderDetail Detail(Guid workOrderId, string kind, string? planName, CreateQmcWorkOrderCommand request) => new()
    {
        WorkOrderId = workOrderId,
        Kind = kind,
        Title = request.Title.Value ?? planName,
        ExtendedStatus = request.Draft.Value == true ? "draft" : "scheduled",
        FailureCode = request.FailureCode.Value,
        Symptom = request.Symptom.Value,
        Cause = request.Cause.Value,
        Remedy = request.Remedy.Value,
        NcrId = request.NcrId.Value,
        ConditionRuleId = request.ConditionRuleId.Value,
        StopsAsset = request.StopsAsset.Value ?? (string.Equals(kind, "corrective", StringComparison.Ordinal) || string.Equals(kind, "breakdown", StringComparison.Ordinal)),
    };

    private async Task AddTasksAsync(Guid workOrderId, MaintenancePlan? plan, IReadOnlyList<QmcWorkOrderTaskInput> sent, CancellationToken cancellationToken)
    {
        var planned = QmcChecklist.Read(plan?.ChecklistJson).Select(x => new QmcWorkOrderTask { Title = x.Title, IsRequired = x.Required });
        var added = sent.Select(x => new QmcWorkOrderTask { Title = x.Title!, IsRequired = x.IsRequired ?? true, Notes = x.Notes });
        var position = 0;
        foreach (var task in planned.Concat(added).ToList())
        {
            task.WorkOrderId = workOrderId;
            task.SortOrder = position++;
            await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<QmcWorkOrderDto> HandleCoreAsync(CreateQmcWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var kind = request.Kind.Value!;
        var plan = request.PlanId.Value is { } planId ? await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) : null;
        var draft = new WorkOrderDraft(
            request.AssetId.Value!.Value,
            QmcWorkOrderKinds.TypeOf(kind),
            request.Priority.Value ?? (string.Equals(kind, "breakdown", StringComparison.Ordinal) ? "critical" : "medium"),
            request.ScheduledDate.Value,
            plan?.Id,
            request.AssignedTechnicianId.Value,
            request.ProblemDescription.Value ?? request.Symptom.Value ?? request.Title.Value,
            request.EstimatedCost.Value ?? 0m);
        var order = await opener.OpenAsync(draft, cancellationToken).ConfigureAwait(false);
        await details.AddAsync(Detail(order.Id, kind, plan?.Name, request), cancellationToken).ConfigureAwait(false);
        await AddTasksAsync(order.Id, plan, request.Tasks.Value ?? [], cancellationToken).ConfigureAwait(false);
        var technicians = (request.TechnicianIds.Value ?? []).Select(Guid.Parse);
        if (request.AssignedTechnicianId.Value is { } assigned)
        {
            technicians = technicians.Append(assigned);
        }

        await desk.SetTechniciansAsync(order.Id, technicians, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await plantStatus.RefreshAsync(order.AssetId, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
