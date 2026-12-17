// <copyright file="GetNonconformityTimelineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Reads the timeline of a non-conformity.</summary>
/// <param name="book">The non-conformities.</param>
public sealed class GetNonconformityTimelineQueryHandler(NonconformityBook book) : IRequestHandler<GetNonconformityTimelineQuery, IReadOnlyList<NonconformityEventDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NonconformityEventDto>> Handle(GetNonconformityTimelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<NonconformityEventDto>> HandleCoreAsync(GetNonconformityTimelineQuery request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.Journal.TimelineAsync(record.Id, cancellationToken).ConfigureAwait(false);
    }
}
