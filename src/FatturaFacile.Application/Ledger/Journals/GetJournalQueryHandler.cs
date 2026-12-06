// <copyright file="GetJournalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="GetJournalQuery"/>.
/// </summary>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
public sealed class GetJournalQueryHandler(IRepository<JournalEntry> entries, IRepository<JournalLine> lines) : IRequestHandler<GetJournalQuery, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(GetJournalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(GetJournalQuery query, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
        var entryId = entry.Id;
        return JournalDto.From(entry, await lines.ListAsync(l => l.JournalEntryId == entryId, cancellationToken).ConfigureAwait(false));
    }
}
