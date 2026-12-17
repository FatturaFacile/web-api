// <copyright file="ConditionWorkOrderRaiser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Opens the predictive work order of a critical reading, at most once per open order and cooldown; the caller saves.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="details">The work order details.</param>
/// <param name="plans">The maintenance plans.</param>
/// <param name="checklists">The raiser that copies plan checklists.</param>
/// <param name="opener">The opener of work orders.</param>
/// <param name="clock">The clock.</param>
public sealed class ConditionWorkOrderRaiser(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> details,
    IRepository<MaintenancePlan> plans,
    QmcPlanWorkOrderRaiser checklists,
    WorkOrderOpener opener,
    IDateTimeProvider clock)
{
    /// <summary>Opens the work order of a critical reading when the rule asks for it.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="value">The measured value.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The work order, or nothing.</returns>
    public Task<MaintenanceWorkOrder?> OpenAsync(QmcConditionRule rule, decimal value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return OpenCoreAsync(rule, value, cancellationToken);
    }

    private async Task<bool> MayOpenAsync(QmcConditionRule rule, CancellationToken cancellationToken)
    {
        if (!rule.AutoWorkOrder || (rule.LastTriggeredAt is { } last && last.AddHours(rule.CooldownHours) > clock.UtcNow))
        {
            return false;
        }

        var ruleId = rule.Id;
        var ids = (await details.ListAsync(x => x.ConditionRuleId == ruleId, cancellationToken).ConfigureAwait(false)).Select(x => x.WorkOrderId).ToList();
        var statuses = MaintenanceStatuses.Open;
        return ids.Count == 0 || !await orders.AnyAsync(x => ids.Contains(x.Id) && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
    }

    private async Task<MaintenanceWorkOrder?> OpenCoreAsync(QmcConditionRule rule, decimal value, CancellationToken cancellationToken)
    {
        if (!await MayOpenAsync(rule, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var plan = rule.PlanId is { } planId ? await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) : null;
        var description = string.Create(CultureInfo.InvariantCulture, $"{rule.Name}: {rule.ParameterCode} = {value:0.######} {rule.Unit} ({rule.Direction} {rule.CriticalThreshold:0.######})");
        var draft = new WorkOrderDraft(rule.AssetId, QmcPlantVocabulary.Predictive, "high", DateOnly.FromDateTime(clock.UtcNow), plan?.Id, TechnicianId: null, description, plan?.EstimatedCost ?? 0m);
        var order = await opener.OpenAsync(draft, cancellationToken).ConfigureAwait(false);
        var detail = new QmcWorkOrderDetail
        {
            WorkOrderId = order.Id,
            Title = rule.Name,
            Kind = QmcPlantVocabulary.Predictive,
            Symptom = description,
            ConditionRuleId = rule.Id,
        };
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        await checklists.AddChecklistAsync(order.Id, plan?.ChecklistJson, cancellationToken).ConfigureAwait(false);
        rule.LastTriggeredAt = clock.UtcNow;
        return order;
    }
}
