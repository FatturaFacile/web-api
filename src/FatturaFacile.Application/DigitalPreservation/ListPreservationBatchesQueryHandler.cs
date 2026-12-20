// <copyright file="ListPreservationBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="ListPreservationBatchesQuery"/>.</summary>
/// <param name="batches">The batches.</param>
/// <param name="presenter">The presenter of the batches.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPreservationBatchesQueryHandler(IRepository<PreservationBatch> batches, PreservationBatchPresenter presenter, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPreservationBatchesQuery, GridResult<PreservationBatchDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PreservationBatchDto>> Handle(ListPreservationBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PreservationBatchDto>> HandleCoreAsync(ListPreservationBatchesQuery request, CancellationToken cancellationToken)
    {
        var query = batches.Query();
        if (request.Status is { } status)
        {
            query = query.Where(b => b.Status == status);
        }

        if (request.Jurisdiction is { } jurisdiction)
        {
            query = query.Where(b => b.Jurisdiction == jurisdiction);
        }

        if (request.DocumentCategory is { } category)
        {
            query = query.Where(b => b.DocumentCategory == category);
        }

        if (request.Search is { Length: > 0 } search)
        {
            query = query.Where(b => b.BatchNumber.Contains(search));
        }

        var ordered = query.OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PreservationBatchListings.Batches, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(mapper.Map<PreservationBatchDto>);
        }

        var build = await presenter.BuilderAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return result.Map(build);
    }
}
