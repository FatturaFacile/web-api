// <copyright file="ListRcaAnalysesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Handles <see cref="ListRcaAnalysesQuery"/>.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="book">The analyses.</param>
public sealed class ListRcaAnalysesQueryHandler(NonconformityBook records, RcaBook book) : IRequestHandler<ListRcaAnalysesQuery, IReadOnlyList<RcaAnalysisDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RcaAnalysisDto>> Handle(ListRcaAnalysesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RcaAnalysisDto>> HandleCoreAsync(ListRcaAnalysesQuery request, CancellationToken cancellationToken)
    {
        var record = await records.RequireAsync(request.NonconformityId, cancellationToken).ConfigureAwait(false);
        var found = await book.OfAsync(record.Id, request.Method, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(book.Describe)];
    }
}
