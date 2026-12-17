// <copyright file="ListComplaintsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="ListComplaintsQuery"/>.</summary>
/// <param name="book">The complaint book.</param>
/// <param name="complaints">The complaints.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListComplaintsQueryHandler(ComplaintBook book, IRepository<QualityComplaint> complaints, IGridQuery gridQuery) : IRequestHandler<ListComplaintsQuery, GridResult<ComplaintDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ComplaintDto>> Handle(ListComplaintsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ComplaintDto>> HandleCoreAsync(ListComplaintsQuery request, CancellationToken cancellationToken)
    {
        var query = complaints.Query();
        if (request.Status is { } status)
        {
            query = query.Where(c => c.Status == status);
        }

        if (request.Severity is { } severity)
        {
            query = query.Where(c => c.Severity == severity);
        }

        if (request.OwnerId is { } owner)
        {
            query = query.Where(c => c.OwnerId == owner);
        }

        if (request.OpenOnly)
        {
            query = query.Where(c => c.Status == QualityVocabulary.Received || c.Status == QualityVocabulary.Investigating || c.Status == QualityVocabulary.Replied);
        }

        var ordered = query.OrderByDescending(c => c.ReceivedAt).ThenByDescending(c => c.Number);
        var result = await gridQuery.ExecuteAsync(ordered, ComplaintListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(book.Describe);
    }
}
