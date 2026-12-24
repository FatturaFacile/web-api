// <copyright file="ListOssReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="ListOssReturnsQuery"/>.</summary>
/// <param name="returns">The returns.</param>
/// <param name="lines">The lines.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="store">The store.</param>
public sealed class ListOssReturnsQueryHandler(
    IRepository<TaxEngineOssReturn> returns,
    IRepository<TaxEngineOssReturnLine> lines,
    IGridQuery gridQuery,
    OssReturnStore store)
    : IRequestHandler<ListOssReturnsQuery, GridResult<OssReturnDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OssReturnDto>> Handle(ListOssReturnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OssReturnDto>> HandleCoreAsync(ListOssReturnsQuery request, CancellationToken cancellationToken)
    {
        var query = returns.Query();
        if (request.RegimeType is { } regime && OssRegimeTypes.All.Contains(regime, StringComparer.Ordinal))
        {
            query = query.Where(r => r.RegimeType == regime);
        }

        if (request.Year is { } year)
        {
            var prefix = year.ToString(CultureInfo.InvariantCulture) + "-Q";
            query = query.Where(r => r.QuarterPeriod.StartsWith(prefix));
        }

        var ordered = query.OrderByDescending(r => r.QuarterPeriod).ThenBy(r => r.RegimeType).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, OssListings.Returns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var all = await lines.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var byReturn = all.ToLookup(l => l.OssReturnId);
        return result.Map(r => store.Present(r, byReturn[r.Id]));
    }
}
