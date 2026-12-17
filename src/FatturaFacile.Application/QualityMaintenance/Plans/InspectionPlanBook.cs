// <copyright file="InspectionPlanBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Loads, changes and describes inspection plans.</summary>
/// <param name="plans">The plans.</param>
/// <param name="items">The characteristics.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InspectionPlanBook(IRepository<QmcInspectionPlan> plans, IRepository<QmcInspectionPlanItem> items, IMapper mapper)
{
    /// <summary>Applies the sent fields to a plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(QmcInspectionPlan plan, InspectionPlanFields body)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(body);
        plan.Name = body.Name.HasValue ? body.Name.Value! : plan.Name;
        plan.Scope = body.Scope.HasValue ? body.Scope.Value! : plan.Scope;
        plan.ItemId = body.ItemId.HasValue ? body.ItemId.Value : plan.ItemId;
        plan.ItemCategory = body.ItemCategory.HasValue ? body.ItemCategory.Value : plan.ItemCategory;
        plan.ProductionOrderId = body.ProductionOrderId.HasValue ? body.ProductionOrderId.Value : plan.ProductionOrderId;
        plan.ProductionOrderReference = body.ProductionOrderReference.HasValue ? body.ProductionOrderReference.Value : plan.ProductionOrderReference;
        if (body.Standards.HasValue)
        {
            plan.Standards = body.Standards.Value is null ? null : JsonSerializer.Serialize(body.Standards.Value);
        }

        plan.SamplingMethod = body.SamplingMethod.Value ?? plan.SamplingMethod;
        plan.AqlLevel = body.AqlLevel.HasValue ? body.AqlLevel.Value : plan.AqlLevel;
        plan.SampleSize = body.SampleSize.HasValue ? body.SampleSize.Value : plan.SampleSize;
        plan.Description = body.Description.HasValue ? body.Description.Value : plan.Description;
        plan.IsActive = body.IsActive.Value ?? plan.IsActive;
    }

    /// <summary>Turns the stored characteristics into input, to clone them.</summary>
    /// <param name="source">The characteristics.</param>
    /// <returns>The input.</returns>
    public static IReadOnlyList<InspectionPlanItemInput> Copy(IReadOnlyList<QmcInspectionPlanItem> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return
        [
            .. source.Select(x => new InspectionPlanItemInput
            {
                CharacteristicCode = x.CharacteristicCode,
                Name = x.Name,
                InspectionType = x.InspectionType,
                Unit = x.Unit,
                Nominal = x.Nominal,
                Lsl = x.Lsl,
                Usl = x.Usl,
                WarningMarginPct = x.WarningMarginPct,
                Severity = x.Severity,
                InstrumentType = x.InstrumentType,
                IsMandatory = x.IsMandatory,
                SortOrder = x.SortOrder,
                MaxDefects = x.MaxDefects,
                Notes = x.Notes,
            }),
        ];
    }

    /// <summary>Loads a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<QmcInspectionPlan> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QmcErrors.PlanNotFound();

    /// <summary>Lists the characteristics of a plan in order.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The characteristics.</returns>
    public async Task<IReadOnlyList<QmcInspectionPlanItem>> ItemsAsync(Guid planId, CancellationToken cancellationToken)
    {
        var found = await items.ListAsync(x => x.PlanId == planId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(x => x.SortOrder).ThenBy(x => x.CharacteristicCode, StringComparer.Ordinal)];
    }

    /// <summary>Adds the characteristics of a plan, without saving.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="inputs">The characteristics.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddItemsAsync(Guid planId, IReadOnlyList<InspectionPlanItemInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return AddItemsCoreAsync(planId, inputs, cancellationToken);
    }

    /// <summary>Removes the characteristics of a plan, without saving.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveItemsAsync(Guid planId, CancellationToken cancellationToken)
    {
        foreach (var item in await ItemsAsync(planId, cancellationToken).ConfigureAwait(false))
        {
            items.Remove(item);
        }
    }

    /// <summary>Describes a plan without its characteristics.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="itemsCount">The number of characteristics.</param>
    /// <returns>The description.</returns>
    public InspectionPlanDto Summarize(QmcInspectionPlan plan, int itemsCount)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return mapper.Map<InspectionPlanDto>(plan) with
        {
            ItemsCount = itemsCount,
            Standards = plan.Standards is null ? null : JsonSerializer.Deserialize<Dictionary<string, bool>>(plan.Standards),
        };
    }

    /// <summary>Describes a plan with its characteristics.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<InspectionPlanDto> DescribeAsync(QmcInspectionPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return DescribeCoreAsync(plan, cancellationToken);
    }

    private async Task<InspectionPlanDto> DescribeCoreAsync(QmcInspectionPlan plan, CancellationToken cancellationToken)
    {
        var found = await ItemsAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        return Summarize(plan, found.Count) with { Items = [.. found.Select(mapper.Map<InspectionPlanItemDto>)] };
    }

    private async Task AddItemsCoreAsync(Guid planId, IReadOnlyList<InspectionPlanItemInput> inputs, CancellationToken cancellationToken)
    {
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            await items.AddAsync(
                new QmcInspectionPlanItem
                {
                    PlanId = planId,
                    CharacteristicCode = input.CharacteristicCode!,
                    Name = input.Name!,
                    InspectionType = input.InspectionType!,
                    Unit = input.Unit,
                    Nominal = input.Nominal,
                    Lsl = input.Lsl,
                    Usl = input.Usl,
                    WarningMarginPct = input.WarningMarginPct ?? 10m,
                    Severity = input.Severity ?? QmcVocabulary.Minor,
                    InstrumentType = input.InstrumentType,
                    IsMandatory = input.IsMandatory ?? true,
                    SortOrder = input.SortOrder ?? index,
                    MaxDefects = input.MaxDefects,
                    Notes = input.Notes,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
