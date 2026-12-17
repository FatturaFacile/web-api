// <copyright file="CmmsPlanBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Reads the maintenance plans with their CMMS details, checklist and parts.</summary>
/// <param name="plans">The plans.</param>
/// <param name="details">The CMMS plan details.</param>
/// <param name="tasks">The checklist steps.</param>
/// <param name="parts">The planned parts.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="products">The catalogue products.</param>
public sealed class CmmsPlanBook(
    IRepository<MaintenancePlan> plans,
    IRepository<CmmsPlanDetail> details,
    IRepository<CmmsPlanTask> tasks,
    IRepository<CmmsPlanPart> parts,
    IRepository<ManagedAsset> assets,
    IRepository<CatalogProduct> products)
{
    /// <summary>Gets a plan of an asset.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The plan does not exist.</exception>
    public async Task<MaintenancePlan> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { AssetId: not null } plan
            ? plan
            : throw AssetManagementErrors.MaintenancePlanNotFound();

    /// <summary>Gets the CMMS details of a plan; a plan created elsewhere gets them from its own fields.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The details.</returns>
    public Task<CmmsPlanDetail> DetailAsync(MaintenancePlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return DetailCoreAsync(plan, cancellationToken);
    }

    /// <summary>Gets the plans that have CMMS data.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The plan identifiers.</returns>
    public async Task<IReadOnlyList<Guid>> PlanIdsAsync(CancellationToken cancellationToken) =>
        [.. (await details.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(x => x.PlanId)];

    /// <summary>Gets the checklist of a plan.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The steps, in order.</returns>
    public async Task<IReadOnlyList<CmmsPlanTask>> TasksAsync(Guid planId, CancellationToken cancellationToken) =>
        [.. (await tasks.ListAsync(x => x.PlanId == planId, cancellationToken).ConfigureAwait(false)).OrderBy(x => x.Sequence)];

    /// <summary>Gets the parts of a plan.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The parts.</returns>
    public Task<IReadOnlyList<CmmsPlanPart>> PartsAsync(Guid planId, CancellationToken cancellationToken) =>
        parts.ListAsync(x => x.PlanId == planId, cancellationToken);

    /// <summary>Describes one plan with its checklist and parts.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public Task<CmmsPlanDto> DescribeAsync(MaintenancePlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return DescribeFullAsync(plan, cancellationToken);
    }

    /// <summary>Describes plans without checklist and parts.</summary>
    /// <param name="rows">The plans.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the same order.</returns>
    public Task<IReadOnlyList<CmmsPlanDto>> ListAsync(IReadOnlyList<MaintenancePlan> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ListCoreAsync(rows, cancellationToken);
    }

    private static CmmsPlanDetail Default(MaintenancePlan plan)
    {
        var timed = !string.Equals(plan.TriggerType, "meter", StringComparison.Ordinal);
        return new CmmsPlanDetail
        {
            PlanId = plan.Id,
            TimeInterval = timed ? Math.Max(1, plan.FrequencyDays) : null,
            TimeUnit = timed ? "days" : null,
            DurationMinutes = (int)Math.Max(1m, (plan.EstimatedDurationHours ?? 1m) * 60m),
        };
    }

    private static CmmsPlanDto Describe(MaintenancePlan plan, CmmsPlanDetail detail, ManagedAsset? asset) => new()
    {
        Id = plan.Id,
        Code = plan.PlanCode,
        Name = plan.Name,
        Description = detail.Description,
        AssetId = plan.AssetId!.Value,
        Asset = asset is null ? null : new CmmsAssetReferenceDto(asset.Id, asset.AssetNumber, asset.Name),
        TriggerType = CmmsPlanVocabulary.ToTrigger(plan.TriggerType),
        TimeInterval = detail.TimeInterval,
        TimeUnit = detail.TimeUnit,
        UsageInterval = plan.MeterIntervalUnits,
        AdvanceNoticeDays = plan.LeadTimeDays,
        ToleranceDays = detail.ToleranceDays,
        EstimatedDurationMinutes = detail.DurationMinutes,
        RequiredSkills = detail.RequiredSkills is { } skills ? JsonSerializer.Deserialize<List<string>>(skills)! : [],
        SafetyInstructions = detail.SafetyInstructions,
        LotoProcedure = detail.LotoProcedure,
        Priority = detail.Priority,
        IsActive = plan.IsActive,
        NextDueDate = plan.NextDueDate,
        NextDueReading = plan.NextDueMeter,
        LastCompletedAt = plan.LastExecutedDate,
        LastCompletedReading = plan.LastExecutedDate is null ? null : plan.LastMeterReading,
        LastGeneratedAt = detail.LastGeneratedAt,
        CreatedAt = plan.CreatedAt,
        UpdatedAt = plan.UpdatedAt,
    };

    private async Task<CmmsPlanDetail> DetailCoreAsync(MaintenancePlan plan, CancellationToken cancellationToken)
    {
        var id = plan.Id;
        var rows = await details.ListAsync(x => x.PlanId == id, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : Default(plan);
    }

    private async Task<CmmsPlanDto> DescribeFullAsync(MaintenancePlan plan, CancellationToken cancellationToken)
    {
        var described = (await ListCoreAsync([plan], cancellationToken).ConfigureAwait(false))[0];
        var steps = (await TasksAsync(plan.Id, cancellationToken).ConfigureAwait(false))
            .Select(x => new CmmsPlanTaskDto
            {
                Id = x.Id,
                Sequence = x.Sequence,
                Title = x.Title,
                Description = x.Description,
                TaskType = x.TaskType,
                Unit = x.Unit,
                MinValue = x.MinValue,
                MaxValue = x.MaxValue,
                IsRequired = x.IsRequired,
            })
            .ToList();
        if (steps.Count == 0)
        {
            steps = [.. QmcChecklist.Read(plan.ChecklistJson).Select((x, index) => new CmmsPlanTaskDto { Sequence = index + 1, Title = x.Title, TaskType = CmmsPlanVocabulary.BooleanTask, IsRequired = x.Required })];
        }

        var planned = await PartsAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        var ids = planned.Select(x => x.ProductId).ToList();
        var byId = (await products.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return described with
        {
            Tasks = steps,
            Parts = [.. planned.Select(x => new CmmsPlanPartDto(x.ProductId, byId.GetValueOrDefault(x.ProductId)?.Sku, byId.GetValueOrDefault(x.ProductId)?.Name, x.Quantity))],
        };
    }

    private async Task<IReadOnlyList<CmmsPlanDto>> ListCoreAsync(IReadOnlyList<MaintenancePlan> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(x => x.Id).ToList();
        var assetIds = rows.Select(x => x.AssetId!.Value).Distinct().ToList();
        var detailByPlan = (await details.ListAsync(x => ids.Contains(x.PlanId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.PlanId);
        var assetById = (await assets.ListAsync(x => assetIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return [.. rows.Select(x => Describe(x, detailByPlan.GetValueOrDefault(x.Id) ?? Default(x), assetById.GetValueOrDefault(x.AssetId!.Value)))];
    }
}
