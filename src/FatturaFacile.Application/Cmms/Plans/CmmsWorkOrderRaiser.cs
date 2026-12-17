// <copyright file="CmmsWorkOrderRaiser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Turns a plan into a preventive work order with its checklist and planned parts.</summary>
/// <param name="book">The plan reader.</param>
/// <param name="opener">Opens work orders.</param>
/// <param name="qualityDetails">The titles of the work orders.</param>
/// <param name="details">The CMMS work order details.</param>
/// <param name="orderTasks">The work order checklists.</param>
/// <param name="taskDetails">The measurement specifications.</param>
/// <param name="plannedParts">The planned parts.</param>
/// <param name="planDetails">The CMMS plan details.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsWorkOrderRaiser(
    CmmsPlanBook book,
    WorkOrderOpener opener,
    IRepository<QmcWorkOrderDetail> qualityDetails,
    IRepository<CmmsWorkOrderDetail> details,
    IRepository<QmcWorkOrderTask> orderTasks,
    IRepository<CmmsWorkOrderTaskDetail> taskDetails,
    IRepository<CmmsWorkOrderPlannedPart> plannedParts,
    IRepository<CmmsPlanDetail> planDetails,
    IRepository<CatalogProduct> products,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
{
    private const int DescriptionLimit = 5000;

    /// <summary>Gets the key of the current cycle of a plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <returns>The key.</returns>
    public static string CycleKey(MaintenancePlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return string.Create(System.Globalization.CultureInfo.InvariantCulture, $"plan:{plan.Id:N}:{plan.NextDueDate:yyyy-MM-dd}:{plan.NextDueMeter:0.##}");
    }

    /// <summary>Opens the work order of a plan. The caller saves.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cycleKey">The cycle key.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The work order.</returns>
    public Task<CmmsWorkOrderDto> CreateAsync(MaintenancePlan plan, string cycleKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(cycleKey);
        return CreateCoreAsync(plan, cycleKey, cancellationToken);
    }

    private static string? Instructions(CmmsPlanDetail detail)
    {
        var skills = detail.RequiredSkills is { } stored ? JsonSerializer.Deserialize<List<string>>(stored)! : [];
        string?[] notes =
        [
            detail.Description,
            detail.SafetyInstructions is { } safety ? "SAFETY: " + safety : null,
            detail.LotoProcedure is { } loto ? "LOTO: " + loto : null,
            skills.Count > 0 ? "SKILLS: " + string.Join(", ", skills) : null,
        ];
        var text = string.Join("\n\n", notes.Where(x => !string.IsNullOrEmpty(x)));
        return text.Length == 0 ? null : text[..Math.Min(text.Length, DescriptionLimit)];
    }

    private async Task<CmmsWorkOrderDto> CreateCoreAsync(MaintenancePlan plan, string cycleKey, CancellationToken cancellationToken)
    {
        var detail = await book.DetailAsync(plan, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var due = plan.NextDueDate is { } next && next > today ? next : today;
        var instructions = Instructions(detail);
        var draft = new WorkOrderDraft(plan.AssetId!.Value, "preventive", CmmsPlanVocabulary.ToOrderPriority(detail.Priority), due, plan.Id, TechnicianId: null, instructions ?? plan.Name, plan.EstimatedCost ?? 0m);
        var order = await opener.OpenAsync(draft, cancellationToken).ConfigureAwait(false);
        order.EnsureIdentity();
        await qualityDetails.AddAsync(new QmcWorkOrderDetail { WorkOrderId = order.Id, Title = plan.Name, Kind = "preventive", ExtendedStatus = CmmsWorkOrderVocabulary.Open }, cancellationToken).ConfigureAwait(false);
        await details.AddAsync(new CmmsWorkOrderDetail { WorkOrderId = order.Id, CycleKey = cycleKey, DueDate = due }, cancellationToken).ConfigureAwait(false);
        var steps = await CopyTasksAsync(plan, order.Id, cancellationToken).ConfigureAwait(false);
        var parts = await CopyPartsAsync(plan.Id, order.Id, cancellationToken).ConfigureAwait(false);
        detail.LastGeneratedAt = clock.UtcNow;
        var detailId = detail.Id;
        if (await planDetails.AnyAsync(x => x.Id == detailId, cancellationToken).ConfigureAwait(false))
        {
            planDetails.Update(detail);
        }

        return new CmmsWorkOrderDto
        {
            Id = order.Id,
            Number = order.WorkOrderNumber,
            Type = order.MaintenanceType,
            Status = CmmsWorkOrderVocabulary.Open,
            Priority = detail.Priority,
            AssetId = order.AssetId,
            PlanId = order.PlanId,
            Title = plan.Name,
            Description = instructions,
            DueDate = order.ScheduledDate,
            Tasks = steps,
            Parts = parts,
        };
    }

    private async Task<IReadOnlyList<CmmsPlanTaskDto>> CopyTasksAsync(MaintenancePlan plan, Guid orderId, CancellationToken cancellationToken)
    {
        var steps = (await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false)).Tasks;
        var copies = new List<CmmsPlanTaskDto>(steps.Count);
        foreach (var step in steps)
        {
            var task = new QmcWorkOrderTask { WorkOrderId = orderId, Title = step.Title, IsRequired = step.IsRequired, SortOrder = step.Sequence - 1 };
            task.EnsureIdentity();
            await orderTasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
            var specification = new CmmsWorkOrderTaskDetail
            {
                TaskId = task.Id,
                Description = step.Description,
                TaskType = step.TaskType,
                Unit = step.Unit,
                MinValue = step.MinValue,
                MaxValue = step.MaxValue,
            };
            await taskDetails.AddAsync(specification, cancellationToken).ConfigureAwait(false);
            copies.Add(step with { Id = task.Id });
        }

        return copies;
    }

    private async Task<IReadOnlyList<CmmsWorkOrderPartDto>> CopyPartsAsync(Guid planId, Guid orderId, CancellationToken cancellationToken)
    {
        var parts = await book.PartsAsync(planId, cancellationToken).ConfigureAwait(false);
        var ids = parts.Select(x => x.ProductId).ToList();
        var costs = (await products.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.CostPrice);
        var planned = new List<CmmsWorkOrderPartDto>(parts.Count);
        foreach (var part in parts)
        {
            var cost = Math.Round(costs.GetValueOrDefault(part.ProductId), 4, MidpointRounding.AwayFromZero);
            var row = new CmmsWorkOrderPlannedPart { WorkOrderId = orderId, ProductId = part.ProductId, Quantity = part.Quantity, UnitCost = cost };
            await plannedParts.AddAsync(row, cancellationToken).ConfigureAwait(false);
            planned.Add(new CmmsWorkOrderPartDto(part.ProductId, part.Quantity, cost));
        }

        return planned;
    }
}
