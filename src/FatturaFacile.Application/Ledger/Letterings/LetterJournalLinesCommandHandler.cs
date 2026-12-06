// <copyright file="LetterJournalLinesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Handles <see cref="LetterJournalLinesCommand"/>: the accounting access is checked first (Laravel policy "manageSettings").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The lettering service.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class LetterJournalLinesCommandHandler(LedgerAccountingAccess access, JournalLetteringService service, ITenantCalendar calendar)
    : IRequestHandler<LetterJournalLinesCommand, LetteringResultDto>
{
    /// <inheritdoc/>
    public Task<LetteringResultDto> Handle(LetterJournalLinesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LetteringResultDto> HandleCoreAsync(LetterJournalLinesCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var ids = command.JournalLineIds!.Select(id => Guid.ParseExact(id, "D")).ToList();
        var on = command.LetteredOn ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await service.LetterAsync(ids, on, cancellationToken).ConfigureAwait(false);
    }
}
