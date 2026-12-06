// <copyright file="RunScheduledJournalsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="RunScheduledJournalsCommand"/>.
/// </summary>
/// <param name="recurring">The recurring journal service.</param>
/// <param name="reversals">The scheduled reversal service.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class RunScheduledJournalsCommandHandler(RecurringJournalService recurring, ScheduledReversalService reversals, ITenantCalendar calendar)
    : IRequestHandler<RunScheduledJournalsCommand, ScheduledJournalsDto>
{
    /// <inheritdoc/>
    public Task<ScheduledJournalsDto> Handle(RunScheduledJournalsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScheduledJournalsDto> HandleCoreAsync(RunScheduledJournalsCommand command, CancellationToken cancellationToken)
    {
        var asOf = command.AsOf ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var recurringResult = await recurring.RunDueAsync(asOf, cancellationToken).ConfigureAwait(false);
        var reversalResult = await reversals.ProcessDueAsync(asOf, cancellationToken).ConfigureAwait(false);
        return new ScheduledJournalsDto(LedgerDateFormat.Day(asOf), recurringResult, reversalResult);
    }
}
