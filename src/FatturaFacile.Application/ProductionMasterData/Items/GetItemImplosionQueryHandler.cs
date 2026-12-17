// <copyright file="GetItemImplosionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Implodes an item over the released revisions effective on the date.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills.</param>
/// <param name="components">The bill lines.</param>
/// <param name="clock">The clock.</param>
public sealed class GetItemImplosionQueryHandler(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<BillOfMaterialsComponent> components,
    IDateTimeProvider clock) : IRequestHandler<GetItemImplosionQuery, ImplosionDto>
{
    private const int MaxDepth = 25;

    private const int MaxRows = 20000;

    /// <inheritdoc/>
    public Task<ImplosionDto> Handle(GetItemImplosionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round6(decimal value) => Math.Round(value, 6, MidpointRounding.AwayFromZero);

    private async Task<ImplosionDto> HandleCoreAsync(GetItemImplosionQuery request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var date = string.IsNullOrEmpty(request.Date)
            ? DateOnly.FromDateTime(clock.UtcNow)
            : DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var released = (await boms.ListAsync(
                b => b.Status != ManufacturingVocabulary.Draft && b.Status != ManufacturingVocabulary.PendingEcoApproval,
                cancellationToken).ConfigureAwait(false))
            .Where(b => (b.EffectiveFrom is null || b.EffectiveFrom <= date) && (b.EffectiveTo is null || b.EffectiveTo >= date))
            .ToDictionary(b => b.Id);
        var bomIds = released.Keys.ToList();
        var lines = await components.ListAsync(c => bomIds.Contains(c.BomId), cancellationToken).ConfigureAwait(false);
        var itemIds = released.Values.Select(b => b.ItemId).Distinct().ToList();
        var parentsById = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var usedBy = lines
            .Where(l => parentsById.ContainsKey(released[l.BomId].ItemId))
            .Select(l => (Line: l, Bom: released[l.BomId], Parent: parentsById[released[l.BomId].ItemId]))
            .OrderBy(u => u.Parent.ItemCode, StringComparer.Ordinal)
            .ToLookup(u => u.Line.ComponentItemId);

        var parents = new List<ImplosionParentDto>();
        var tops = new Dictionary<Guid, ImplosionTopDto>();
        var queue = new Queue<(Guid Child, decimal Coefficient, List<Guid> Seen, List<string> Trail)>();
        queue.Enqueue((item.Id, 1m, [item.Id], [item.ItemCode]));
        while (queue.TryDequeue(out var step))
        {
            if (step.Seen.Count > MaxDepth || parents.Count > MaxRows)
            {
                throw MasterDataErrors.BomTooDeep(MaxDepth);
            }

            foreach (var (line, bom, parent) in usedBy[step.Child])
            {
                if (step.Seen.Contains(parent.Id))
                {
                    throw MasterDataErrors.BomCircular([.. step.Trail, parent.ItemCode]);
                }

                var yield = line.YieldPercentage > 0m ? line.YieldPercentage / 100m : 1m;
                var factor = line.QuantityPer * (1m + (line.ScrapPercentage / 100m)) / yield / (bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m);
                var cumulative = step.Coefficient * factor;
                List<string> trail = [.. step.Trail, parent.ItemCode];
                var isTop = !usedBy.Contains(parent.Id);
                parents.Add(new ImplosionParentDto
                {
                    Level = step.Seen.Count,
                    ParentItemId = parent.Id,
                    ParentItemCode = parent.ItemCode,
                    ParentItemName = parent.Name,
                    ParentItemType = parent.ItemType,
                    BomId = bom.Id,
                    BomNumber = bom.BomNumber,
                    Revision = bom.Revision,
                    IsPhantom = string.Equals(parent.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal)
                        || string.Equals(bom.BomType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal),
                    QuantityPer = line.QuantityPer,
                    CumulativeCoefficient = Round6(cumulative),
                    IsTopLevel = isTop,
                    Path = trail,
                });
                if (isTop)
                {
                    var previous = tops.GetValueOrDefault(parent.Id)?.CumulativeCoefficient ?? 0m;
                    tops[parent.Id] = new ImplosionTopDto(parent.Id, parent.ItemCode, parent.Name, previous + cumulative);
                }

                queue.Enqueue((parent.Id, cumulative, [.. step.Seen, parent.Id], trail));
            }
        }

        return new ImplosionDto(
            item.Id,
            item.ItemCode,
            date,
            parents,
            [.. tops.Values.Select(t => t with { CumulativeCoefficient = Round6(t.CumulativeCoefficient) })]);
    }
}
