// <copyright file="CmmsPlanWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Writes the fields of a maintenance plan and derives its next due date and reading.</summary>
/// <param name="assets">The asset reader.</param>
/// <param name="book">The plan reader.</param>
/// <param name="plans">The plans.</param>
/// <param name="details">The CMMS plan details.</param>
/// <param name="tasks">The checklist steps.</param>
/// <param name="parts">The planned parts.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="calendar">The company calendar.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsPlanWriter(
    CmmsAssetBook assets,
    CmmsPlanBook book,
    IRepository<MaintenancePlan> plans,
    IRepository<CmmsPlanDetail> details,
    IRepository<CmmsPlanTask> tasks,
    IRepository<CmmsPlanPart> parts,
    IRepository<Domain.Catalog.CatalogProduct> products,
    ITenantCalendar calendar)
{
    /// <summary>Applies the fields to a plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="detail">Its CMMS details.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="isNew">Whether the plan is being created.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(MaintenancePlan plan, CmmsPlanDetail detail, CmmsPlanFields fields, bool isNew, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(detail);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(plan, detail, fields, isNew, cancellationToken);
    }

    private static void Copy(MaintenancePlan plan, CmmsPlanDetail detail, CmmsPlanFields fields)
    {
        plan.Name = fields.Name.Value ?? plan.Name;
        plan.IsActive = fields.IsActive.Value ?? plan.IsActive;
        plan.LeadTimeDays = fields.AdvanceNoticeDays.Value ?? plan.LeadTimeDays;
        plan.MeterIntervalUnits = fields.UsageInterval.Or(plan.MeterIntervalUnits);
        detail.Description = fields.Description.Or(detail.Description);
        detail.TimeInterval = fields.TimeInterval.Or(detail.TimeInterval);
        detail.TimeUnit = fields.TimeUnit.Or(detail.TimeUnit);
        detail.ToleranceDays = fields.ToleranceDays.Value ?? detail.ToleranceDays;
        detail.DurationMinutes = fields.EstimatedDurationMinutes.Value ?? detail.DurationMinutes;
        detail.Priority = fields.Priority.Value ?? detail.Priority;
        detail.SafetyInstructions = fields.SafetyInstructions.Or(detail.SafetyInstructions);
        detail.LotoProcedure = fields.LotoProcedure.Or(detail.LotoProcedure);
        if (fields.RequiredSkills.HasValue)
        {
            detail.RequiredSkills = fields.RequiredSkills.Value is { } skills ? JsonSerializer.Serialize(skills) : null;
        }

        plan.EstimatedDurationHours = AssetFormat.Round2(detail.DurationMinutes / 60m);
    }

    private async Task ApplyCoreAsync(MaintenancePlan plan, CmmsPlanDetail detail, CmmsPlanFields fields, bool isNew, CancellationToken cancellationToken)
    {
        if (fields.Code.Value is { } code && !string.Equals(code, plan.PlanCode, StringComparison.Ordinal))
        {
            if (await plans.AnyAsync(x => x.PlanCode == code, cancellationToken).ConfigureAwait(false))
            {
                throw CmmsErrors.PlanCodeExists();
            }

            plan.PlanCode = code;
        }

        Copy(plan, detail, fields);
        var trigger = fields.TriggerType.Value ?? CmmsPlanVocabulary.ToTrigger(plan.TriggerType);
        var usesTime = !string.Equals(trigger, CmmsPlanVocabulary.UsageTrigger, StringComparison.Ordinal);
        var usesMeter = !string.Equals(trigger, CmmsPlanVocabulary.TimeTrigger, StringComparison.Ordinal);
        var calendarMissing = usesTime && (detail.TimeInterval is null || detail.TimeUnit is null);
        if (calendarMissing || (usesMeter && plan.MeterIntervalUnits is not > 0m))
        {
            throw CmmsErrors.PlanTriggerIncomplete(trigger);
        }

        plan.TriggerType = CmmsPlanVocabulary.ToPlanTrigger(trigger);
        await AnchorAsync(plan, detail, fields, isNew, usesTime, usesMeter, cancellationToken).ConfigureAwait(false);
        if (fields.Tasks.HasValue)
        {
            await ReplaceTasksAsync(plan, fields.Tasks.Value ?? [], cancellationToken).ConfigureAwait(false);
        }

        if (fields.Parts.HasValue)
        {
            await ReplacePartsAsync(plan.Id, fields.Parts.Value ?? [], cancellationToken).ConfigureAwait(false);
        }

        await SaveDetailAsync(detail, cancellationToken).ConfigureAwait(false);
        if (!isNew)
        {
            plans.Update(plan);
        }
    }

    private async Task AnchorAsync(MaintenancePlan plan, CmmsPlanDetail detail, CmmsPlanFields fields, bool isNew, bool usesTime, bool usesMeter, CancellationToken cancellationToken)
    {
        var restart = fields.StartDate.Value;
        if (isNew || restart is not null)
        {
            detail.AnchorDate = restart ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        }

        // An execution after the start, recorded by any maintenance module, begins the cycle.
        var anchor = restart is null && plan.LastExecutedDate > detail.AnchorDate ? plan.LastExecutedDate : detail.AnchorDate;
        anchor ??= await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        plan.NextDueDate = usesTime ? CmmsPlanVocabulary.NextDate(anchor.Value, detail.TimeInterval!.Value, detail.TimeUnit!) : null;
        plan.FrequencyDays = usesTime ? CmmsPlanVocabulary.IntervalDays(detail.TimeInterval!.Value, detail.TimeUnit!) : plan.FrequencyDays;
        if (!usesMeter)
        {
            plan.MeterIntervalUnits = null;
            plan.NextDueMeter = null;
            return;
        }

        var (asset, _) = await assets.DetailAsync(plan.AssetId!.Value, cancellationToken).ConfigureAwait(false);
        var (profile, _) = await assets.ProfileAsync(plan.AssetId!.Value, cancellationToken).ConfigureAwait(false);
        plan.MeterCode = CmmsVocabulary.MeterCode(asset.MeterType ?? CmmsVocabulary.CustomMeter, profile.HoursMeterCode);
        if (isNew || restart is not null || plan.LastMeterReading is null)
        {
            var latest = await assets.LatestReadingAsync(plan.AssetId.Value, plan.MeterCode, DateTime.MaxValue, cancellationToken).ConfigureAwait(false);
            plan.LastMeterReading = latest?.ReadingValue ?? 0m;
        }

        plan.NextDueMeter = AssetFormat.Round2(plan.LastMeterReading.Value + plan.MeterIntervalUnits!.Value);
    }

    private async Task SaveDetailAsync(CmmsPlanDetail detail, CancellationToken cancellationToken)
    {
        if (await details.AnyAsync(x => x.Id == detail.Id, cancellationToken).ConfigureAwait(false))
        {
            details.Update(detail);
        }
        else
        {
            await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ReplaceTasksAsync(MaintenancePlan plan, IReadOnlyList<CmmsPlanTaskInput> inputs, CancellationToken cancellationToken)
    {
        foreach (var existing in await book.TasksAsync(plan.Id, cancellationToken).ConfigureAwait(false))
        {
            tasks.Remove(existing);
        }

        var sequence = 0;
        foreach (var input in inputs)
        {
            var task = new CmmsPlanTask
            {
                PlanId = plan.Id,
                Sequence = ++sequence,
                Title = input.Title!,
                Description = input.Description,
                TaskType = input.TaskType!,
                Unit = input.Unit,
                MinValue = input.MinValue,
                MaxValue = input.MaxValue,
                IsRequired = input.IsRequired ?? true,
            };
            await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        }

        // The quality and maintenance module reads the checklist of the shared plan.
        plan.ChecklistJson = QmcChecklist.Write(inputs.Select(x => new QmcChecklistInput { Title = x.Title, Required = x.IsRequired }));
    }

    private async Task ReplacePartsAsync(Guid planId, IReadOnlyList<CmmsPlanPartInput> inputs, CancellationToken cancellationToken)
    {
        foreach (var existing in await parts.ListAsync(x => x.PlanId == planId, cancellationToken).ConfigureAwait(false))
        {
            parts.Remove(existing);
        }

        for (var index = 0; index < inputs.Count; index++)
        {
            var productId = inputs[index].ProductId!.Value;
            if (!await products.AnyAsync(x => x.Id == productId, cancellationToken).ConfigureAwait(false))
            {
                throw CmmsErrors.ProductInvalid(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"parts.{index}.product_id"));
            }

            var part = new CmmsPlanPart { PlanId = planId, ProductId = productId, Quantity = inputs[index].Quantity ?? 1m };
            await parts.AddAsync(part, cancellationToken).ConfigureAwait(false);
        }
    }
}
