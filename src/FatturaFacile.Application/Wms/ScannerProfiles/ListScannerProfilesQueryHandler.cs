// <copyright file="ListScannerProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Handles <see cref="ListScannerProfilesQuery"/>.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListScannerProfilesQueryHandler(IRepository<ScannerProfile> profiles, ScannerProfileReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListScannerProfilesQuery, GridResult<ScannerProfileDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ScannerProfileDto>> Handle(ListScannerProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ScannerProfile> Narrow(IQueryable<ScannerProfile> query, ListScannerProfilesQuery request)
    {
        if (!string.IsNullOrEmpty(request.VendorDriver))
        {
            var driver = request.VendorDriver;
            query = query.Where(p => p.VendorDriver == driver);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(p => p.Code.ToUpperInvariant().Contains(term) || p.Name.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<ScannerProfileDto>> HandleCoreAsync(ListScannerProfilesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(profiles.Query(), request).OrderBy(p => p.Code).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(source, ScannerProfileGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ScannerProfileDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ScannerProfileDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
