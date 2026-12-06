// <copyright file="GetRecurringJournalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="GetRecurringJournalQuery"/>.
/// </summary>
/// <param name="templates">The recurring journal repository.</param>
/// <param name="runs">The run repository.</param>
public sealed class GetRecurringJournalQueryHandler(IRepository<RecurringJournal> templates, IRepository<RecurringJournalRun> runs)
    : IRequestHandler<GetRecurringJournalQuery, RecurringJournalDto>
{
    /// <inheritdoc/>
    public Task<RecurringJournalDto> Handle(GetRecurringJournalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringJournalDto> HandleCoreAsync(GetRecurringJournalQuery query, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.RecurringMissing();
        var templateId = template.Id;
        return RecurringJournalDto.From(template, await runs.ListAsync(r => r.RecurringJournalId == templateId, cancellationToken).ConfigureAwait(false));
    }
}
