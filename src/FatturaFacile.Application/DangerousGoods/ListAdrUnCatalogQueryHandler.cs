// <copyright file="ListAdrUnCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the catalogue.</summary>
/// <param name="catalog">The catalog dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ListAdrUnCatalogQueryHandler(
    IRepository<AdrUnCatalogEntry> catalog,
    IMapper mapper)
    : IRequestHandler<ListAdrUnCatalogQuery, GridPagedResult<AdrUnCatalogEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<AdrUnCatalogEntryDto>> Handle(ListAdrUnCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<AdrUnCatalogEntryDto>> HandleCoreAsync(ListAdrUnCatalogQuery request, CancellationToken cancellationToken)
    {
        var tunnel = AdrCodes.NormalizeTunnel(request.TunnelCode) is { } code ? "(" + code + ")" : null;
        var needle = request.Search?.Trim();
        var found = (await catalog.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Where(e => Matches(e, needle) && IsOfClass(e, request) && (tunnel is null || string.Equals(e.TunnelRestrictionCode, tunnel, StringComparison.Ordinal)))
            .OrderBy(e => e.UnNumber, StringComparer.Ordinal)
            .ThenBy(e => e.PackingGroup, StringComparer.Ordinal)
            .ToList();
        return DangerousGoodsPaging.Page(mapper.Map<IReadOnlyList<AdrUnCatalogEntryDto>>(found), request.Page, request.PerPage);
    }

    private static bool Matches(AdrUnCatalogEntry entry, string? needle) =>
        string.IsNullOrEmpty(needle)
        || new[] { entry.UnNumber, entry.ProperShippingNameIt, entry.ProperShippingNameDe, entry.ProperShippingNameFr, entry.ProperShippingNameEn }
            .Any(v => v.Contains(needle, StringComparison.OrdinalIgnoreCase));

    private static bool IsOfClass(AdrUnCatalogEntry entry, ListAdrUnCatalogQuery request) =>
        string.Equals(entry.HazardClass, request.HazardClass ?? entry.HazardClass, StringComparison.Ordinal)
        && (request.PackingGroup is null || string.Equals(entry.PackingGroup, request.PackingGroup, StringComparison.Ordinal));
}
