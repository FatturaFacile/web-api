// <copyright file="ListArubaDownloadsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaDownloadsQuery"/>.</summary>
/// <param name="downloads">The download requests.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListArubaDownloadsQueryHandler(IRepository<ArubaDownload> downloads, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListArubaDownloadsQuery, GridResult<ArubaDownloadDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ArubaDownloadDto>> Handle(ListArubaDownloadsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ArubaDownloadDto>> HandleCoreAsync(ListArubaDownloadsQuery request, CancellationToken cancellationToken)
    {
        var ordered = downloads.Query().OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ArubaListings.Downloads, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ArubaDownloadDto>);
    }
}
