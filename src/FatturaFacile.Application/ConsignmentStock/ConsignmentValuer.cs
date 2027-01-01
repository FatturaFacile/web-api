// <copyright file="ConsignmentValuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The open lots with their value: our goods at cost (the agreed price when there is none), supplier goods at the agreed price.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="agreements">The agreements.</param>
public sealed class ConsignmentValuer(IRepository<ConsignmentLotPosition> lots, IRepository<ConsignmentAgreement> agreements)
{
    /// <summary>The unit value of a lot.</summary>
    /// <param name="lot">The lot.</param>
    /// <param name="product">The product.</param>
    /// <param name="direction">The direction.</param>
    /// <returns>The value.</returns>
    public static decimal UnitValue(ConsignmentLotPosition lot, CatalogProduct? product, string direction)
    {
        ArgumentNullException.ThrowIfNull(lot);
        var cost = product?.CostPrice ?? 0m;
        return ConsignmentRules.IsOutbound(direction) && cost > 0m ? cost : lot.UnitPrice;
    }

    /// <summary>The lots that hold goods, with their agreement.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lots.</returns>
    public async Task<IReadOnlyList<(ConsignmentLotPosition Lot, ConsignmentAgreement Agreement)>> OpenAsync(CancellationToken cancellationToken)
    {
        string[] statuses = [.. ConsignmentVocabulary.OpenLotStatuses];
        var rows = await lots.ListAsync(l => statuses.Contains(l.Status), cancellationToken).ConfigureAwait(false);
        var owners = (await agreements.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var held = rows
            .Where(l => l.RemainingQuantity > 0m && owners.ContainsKey(l.AgreementId))
            .OrderBy(l => l.DeliveryDate)
            .ThenBy(l => l.Id);
        return held.Select(l => (l, owners[l.AgreementId])).ToList();
    }
}
