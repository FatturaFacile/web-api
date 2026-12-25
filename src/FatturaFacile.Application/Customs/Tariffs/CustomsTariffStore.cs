// <copyright file="CustomsTariffStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Finds and presents the tariff grids of the company.</summary>
/// <param name="grids">The grids.</param>
/// <param name="rates">The rates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CustomsTariffStore(IRepository<CustomsTariffGrid> grids, IRepository<CustomsTariffGridRate> rates, IMapper mapper)
{
    /// <summary>Gets a tracked grid.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The grid.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The grid does not exist in the company.</exception>
    public async Task<CustomsTariffGrid> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await grids.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.TariffGridNotFound();

    /// <summary>Lists the rates of a grid.</summary>
    /// <param name="gridId">The grid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates, oldest first.</returns>
    public async Task<IReadOnlyList<CustomsTariffGridRate>> RatesAsync(Guid gridId, CancellationToken cancellationToken)
    {
        var found = await rates.ListAsync(r => r.TariffGridId == gridId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)];
    }

    /// <summary>Presents a grid without its rates.</summary>
    /// <param name="grid">The grid.</param>
    /// <returns>The presentation.</returns>
    public CustomsTariffGridDto Present(CustomsTariffGrid grid) => mapper.Map<CustomsTariffGridDto>(grid);

    /// <summary>Presents a rate.</summary>
    /// <param name="rate">The rate.</param>
    /// <returns>The presentation.</returns>
    public CustomsTariffRateDto Present(CustomsTariffGridRate rate) => mapper.Map<CustomsTariffRateDto>(rate);
}
