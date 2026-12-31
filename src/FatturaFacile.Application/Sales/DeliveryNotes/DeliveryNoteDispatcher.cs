// <copyright file="DeliveryNoteDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Issues a delivery note because the goods leave (Laravel "DeliveryFulfillmentService::dispatchDelivery"): the note
/// becomes issued and dispatched, with the departure time of the note, else the current time on the calendar of the
/// tenant. The stock of the tracked products leaving the warehouse, the credit check, the batch and serial compliance
/// and the dispatch events belong to modules that are not ported yet.
/// </summary>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="guards">The checks other modules run before the note leaves.</param>
/// <param name="observers">What other modules do once the note has left.</param>
public sealed class DeliveryNoteDispatcher(ITenantCalendar calendar, IDateTimeProvider clock, IEnumerable<IDeliveryNoteDispatchGuard>? guards = null, IEnumerable<IDeliveryNoteDispatchObserver>? observers = null)
{
    /// <summary>
    /// Issues a note; nothing is saved.
    /// </summary>
    /// <param name="note">The tracked draft note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the note is issued.</returns>
    public Task DispatchAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return DispatchCoreAsync(note, cancellationToken);
    }

    private async Task DispatchCoreAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        foreach (var guard in guards ?? [])
        {
            await guard.EnsureDispatchableAsync(note, cancellationToken).ConfigureAwait(false);
        }

        var localNow = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        note.Issue(clock.UtcNow, localNow);

        foreach (var observer in observers ?? [])
        {
            await observer.DispatchedAsync(note, cancellationToken).ConfigureAwait(false);
        }
    }
}
