// <copyright file="RunRecurringJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="RunRecurringJournalCommand"/>.
/// </summary>
/// <param name="recurring">The recurring journal service.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class RunRecurringJournalCommandHandler(RecurringJournalService recurring, ITenantCalendar calendar) : IRequestHandler<RunRecurringJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(RunRecurringJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(RunRecurringJournalCommand command, CancellationToken cancellationToken)
    {
        var asOf = command.AsOf ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return JournalDto.From(await recurring.RunNextAsync(command.Id, asOf, cancellationToken).ConfigureAwait(false));
    }
}
