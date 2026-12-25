// <copyright file="CalculateLotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="CalculateLotsQuery"/>.</summary>
/// <param name="views">The perimeters.</param>
/// <param name="lotViews">The lots.</param>
/// <param name="nodes">The entities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CalculateLotsQueryHandler(PerimeterViews views, GroupLotViews lotViews, IRepository<OwnershipNode> nodes, IMapper mapper)
    : IRequestHandler<CalculateLotsQuery, LotCalculationDto>
{
    /// <inheritdoc/>
    public Task<LotCalculationDto> Handle(CalculateLotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotCalculationDto> HandleCoreAsync(CalculateLotsQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var stored = await lotViews.LoadAsync(perimeter.Id, cancellationToken).ConfigureAwait(false);
        var infos = GroupNodeInfoFactory.Create(await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false));
        var byId = infos.ToDictionary(n => n.Id);
        var shown = await lotViews.ViewAsync(perimeter.Id, stored, cancellationToken).ConfigureAwait(false);
        var sources = stored.ToDictionary(l => l.Id);

        List<CalculatedLotDto> items = [];
        foreach (var view in shown)
        {
            var lot = sources[view.Id];
            var (gain, depreciation, net, marginPct) = GroupUnrealizedProfit.Amounts(lot);
            items.Add(mapper.Map<CalculatedLotDto>(lot) with
            {
                SellerName = view.SellerName,
                BuyerName = view.BuyerName,
                SellerMarginPct = GroupMath.Text(marginPct),
                UpiAmount = GroupMath.Text(gain),
                DtaAmount = GroupMath.Text(GroupMath.PercentOf(net, lot.BuyerTaxRatePct)),
                DepreciationAdjustment = GroupMath.Text(depreciation),
                NetUnrealized = GroupMath.Text(net),
                Factor = GroupMath.Factor(GroupLotCalculator.Factor(lot, byId) ?? 1m),
            });
        }

        return new LotCalculationDto(items, GroupLotCalculator.Totals(stored, infos));
    }
}
