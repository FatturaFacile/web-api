// <copyright file="ListOcrInboxQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="ListOcrInboxQuery"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListOcrInboxQueryHandler(IRepository<OcrExtractionJob> jobs, IGridQuery gridQuery, OcrJobPresenter presenter)
    : IRequestHandler<ListOcrInboxQuery, GridResult<OcrJobDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OcrJobDto>> Handle(ListOcrInboxQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OcrJobDto>> HandleCoreAsync(ListOcrInboxQuery request, CancellationToken cancellationToken)
    {
        var query = jobs.Query();
        if (request.JobId is { } jobId)
        {
            query = query.Where(j => j.Id == jobId);
        }
        else if (request.Status is { } status)
        {
            query = query.Where(j => j.Status == status);
        }
        else
        {
            string[] inbox = [.. OcrJobStatuses.Inbox];
            query = query.Where(j => inbox.Contains(j.Status));
        }

        var ordered = query.OrderByDescending(j => j.CreatedAt).ThenBy(j => j.Id);
        var result = await gridQuery.ExecuteAsync(ordered, OcrListings.Jobs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(presenter.Present);
    }
}
