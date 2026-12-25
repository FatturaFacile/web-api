// <copyright file="GetJournalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetJournalQuery"/>.</summary>
/// <param name="journalViews">The journalViews.</param>
public sealed class GetJournalQueryHandler(GroupJournalViews journalViews)
    : IRequestHandler<GetJournalQuery, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(GetJournalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(GetJournalQuery request, CancellationToken cancellationToken)
    {
        var journal = await journalViews.RequireAsync(request.JournalId, cancellationToken).ConfigureAwait(false);
        return await journalViews.ViewAsync(journal, cancellationToken).ConfigureAwait(false);
    }
}
