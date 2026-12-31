// <copyright file="BondedViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Builds the lot views with the authorization code, regime and currency.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BondedViews(IRepository<CustomsWarehouseAuthorization> authorizations, IMapper mapper)
{
    /// <summary>The views of the lots.</summary>
    /// <param name="lots">The lots.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<MrnLotDto>> LotsAsync(IReadOnlyList<BondedMrnLot> lots, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lots);
        return LotsCoreAsync(lots, cancellationToken);
    }

    private async Task<IReadOnlyList<MrnLotDto>> LotsCoreAsync(IReadOnlyList<BondedMrnLot> lots, CancellationToken cancellationToken)
    {
        var ids = lots.Select(l => l.AuthorizationId).Distinct().ToList();
        var found = (await authorizations.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        return lots
            .Select(lot =>
            {
                var view = mapper.Map<MrnLotDto>(lot);
                if (found.TryGetValue(lot.AuthorizationId, out var authorization))
                {
                    view.AuthorizationCode = authorization.AuthorizationCode;
                    view.RegimeType = authorization.RegimeType;
                    view.Currency = authorization.Currency;
                }

                return view;
            })
            .ToList();
    }
}
