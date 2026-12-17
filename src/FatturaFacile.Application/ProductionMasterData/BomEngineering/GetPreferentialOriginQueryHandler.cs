// <copyright file="GetPreferentialOriginQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Values the materials of the multi-level BOM against the ex-works price.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="items">The items.</param>
/// <param name="exploder">The exploder.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPreferentialOriginQueryHandler(
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingItem> items,
    MultiLevelBomExploder exploder,
    IDateTimeProvider clock) : IRequestHandler<GetPreferentialOriginQuery, PreferentialOriginDto>
{
    private const string Originating = "originating";

    private const decimal DefaultThreshold = 50m;

    /// <inheritdoc/>
    public Task<PreferentialOriginDto> Handle(GetPreferentialOriginQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsOriginating(ManufacturingItem item) => string.Equals(item.OriginStatus, Originating, StringComparison.Ordinal);

    private async Task<PreferentialOriginDto> HandleCoreAsync(GetPreferentialOriginQuery request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        var product = await items.GetByIdAsync(bom.ItemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var quantity = bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m;
        var exWorks = product.ExwPrice * quantity;
        if (exWorks <= 0m)
        {
            throw BomEngineeringErrors.NoExWorksPrice(product.ItemCode);
        }

        var date = BomAnalysisParameters.Date(request.Date) ?? DateOnly.FromDateTime(clock.UtcNow);
        var explosion = await exploder.ExplodeAsync(bom, quantity, date, multiLevel: true, flattenPhantoms: true, cancellationToken).ConfigureAwait(false);
        var ids = explosion.Lines.Select(l => l.ComponentItemId).Distinct().ToList();
        var found = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);

        // An originating sub-assembly counts as one originating material (cumulation).
        var cumulated = explosion.Lines.Where(l => l.HasBom && IsOriginating(found[l.ComponentItemId])).Select(l => l.ComponentItemCode).ToHashSet(StringComparer.Ordinal);
        var lines = new List<PreferentialOriginLineDto>();
        foreach (var line in explosion.Lines)
        {
            var item = found[line.ComponentItemId];
            var covered = line.Path.Skip(1).SkipLast(1).Any(cumulated.Contains);
            if (covered || (line.HasBom && !cumulated.Contains(line.ComponentItemCode)))
            {
                continue;
            }

            var unit = item.StandardCost > 0m ? item.StandardCost : item.CurrentCost;
            var value = MasterDataRules.Round(line.EffectiveQuantity * unit);
            lines.Add(new(item.Id, item.ItemCode, line.EffectiveQuantity, unit, value, IsOriginating(item), line.Path));
        }

        var originating = lines.Where(l => l.Originating).Sum(l => l.Value);
        var other = lines.Where(l => !l.Originating).Sum(l => l.Value);
        var percentage = Math.Round(other / exWorks * 100m, 2, MidpointRounding.AwayFromZero);
        var threshold = BomAnalysisParameters.Number(request.ThresholdPercentage) ?? DefaultThreshold;
        return new(bom.Id, product.Id, quantity, MasterDataRules.Round(exWorks), originating, other, percentage, threshold, percentage <= threshold, lines);
    }
}
