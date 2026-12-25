// <copyright file="ListJournalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListJournalsQuery"/>.</summary>
/// <param name="views">The views.</param>
/// <param name="journalViews">The journalViews.</param>
public sealed class ListJournalsQueryHandler(PerimeterViews views, GroupJournalViews journalViews)
    : IRequestHandler<ListJournalsQuery, IReadOnlyList<JournalDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<JournalDto>> Handle(ListJournalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<JournalDto>> HandleCoreAsync(ListJournalsQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        return await journalViews.ListAsync(perimeter.Id, request.Phase, cancellationToken).ConfigureAwait(false);
    }
}
