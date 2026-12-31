// <copyright file="GeoPriceListViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Builds the views of the geographic price lists.</summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="overrides">The item prices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GeoPriceListViews(IRepository<GeographicRegionalPriceList> priceLists, IRepository<GeographicPriceListItemOverride> overrides, IMapper mapper)
{
    /// <summary>Gets a price list or refuses.</summary>
    /// <param name="id">The list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored price list.</returns>
    /// <exception cref="EntityNotFoundException">The list does not exist.</exception>
    public async Task<GeographicRegionalPriceList> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await priceLists.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw MultiBranchErrors.PriceListNotFound();

    /// <summary>Gets the view of a list with its item prices.</summary>
    /// <param name="list">The list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GeoPriceListDto> ViewAsync(GeographicRegionalPriceList list, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        return ViewCoreAsync(list, cancellationToken);
    }

    /// <summary>Fills the number of item prices of the views.</summary>
    /// <param name="views">The views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed views.</returns>
    public Task<IReadOnlyList<GeoPriceListDto>> WithOverrideCountsAsync(IReadOnlyList<GeoPriceListDto> views, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(views);
        return WithOverrideCountsCoreAsync(views, cancellationToken);
    }

    private async Task<GeoPriceListDto> ViewCoreAsync(GeographicRegionalPriceList list, CancellationToken cancellationToken)
    {
        var id = list.Id;
        var rows = await overrides.ListAsync(o => o.GeoPriceListId == id, cancellationToken).ConfigureAwait(false);
        List<GeoPriceOverrideDto> items = [.. rows.OrderBy(o => o.ProductId).ThenBy(o => o.MinQuantity).Select(mapper.Map<GeoPriceOverrideDto>)];
        return mapper.Map<GeoPriceListDto>(list) with { Overrides = items, OverridesCount = items.Count };
    }

    private async Task<IReadOnlyList<GeoPriceListDto>> WithOverrideCountsCoreAsync(IReadOnlyList<GeoPriceListDto> views, CancellationToken cancellationToken)
    {
        var ids = views.Select(v => v.Id).ToList();
        var rows = await overrides.ListAsync(o => ids.Contains(o.GeoPriceListId), cancellationToken).ConfigureAwait(false);
        var counts = rows.GroupBy(o => o.GeoPriceListId).ToDictionary(g => g.Key, g => g.Count());
        return [.. views.Select(v => v with { OverridesCount = counts.GetValueOrDefault(v.Id) })];
    }
}
