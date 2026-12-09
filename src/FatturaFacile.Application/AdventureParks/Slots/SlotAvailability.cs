// <copyright file="SlotAvailability.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Availability engine of the timed slots. The stock of a size is the number of harnesses of that size that are in the park and valid
/// on the day (not blocked by their life or their EN 365 inspection) minus the harnesses held by the active tickets of the slots that
/// overlap [start - buffer, end + buffer] of the slot being asked about.
/// </summary>
/// <param name="slots">Reads the slots.</param>
/// <param name="assets">The equipment.</param>
/// <param name="tickets">The tickets.</param>
/// <param name="lines">The ticket lines.</param>
/// <param name="settings">The parameters of the park.</param>
public sealed class SlotAvailability(SlotLookup slots, IRepository<PpeAsset> assets, IRepository<Ticket> tickets, IRepository<TicketLine> lines, ParkSettingsReader settings)
{
    /// <summary>Loads what the stock of a day is computed from.</summary>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The harnesses, the active tickets and the buffer.</returns>
    public async Task<DayStock> LoadAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var park = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var harnesses = await assets
            .ListAsync(a => a.Category == PpeCategories.Harness && AdventureParksDefaults.BookableSizes.Contains(a.Size), cancellationToken)
            .ConfigureAwait(false);
        var active = await tickets
            .ListAsync(t => t.SlotDate == date && t.Status != TicketStatuses.Returned && t.Status != TicketStatuses.NoShow, cancellationToken)
            .ConfigureAwait(false);
        var ids = active.Select(t => t.Id).ToList();
        var rows = ids.Count == 0
            ? []
            : await lines.ListAsync(l => ids.Contains(l.TicketId), cancellationToken).ConfigureAwait(false);
        var byTicket = rows.ToLookup(l => l.TicketId);
        return new DayStock(date, harnesses, [.. active.Select(t => new ActiveTicket(t, [.. byTicket[t.Id]]))], park.BufferMinutes);
    }

    /// <summary>Gets the slots of a day with their stock per size.</summary>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The slots by start time.</returns>
    public async Task<IReadOnlyList<SlotAvailabilityDto>> SlotsForAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var templates = await slots.AllAsync(cancellationToken).ConfigureAwait(false);
        var day = await LoadAsync(date, cancellationToken).ConfigureAwait(false);
        return
        [
            .. templates.Select(slot => new SlotAvailabilityDto(
                slot.Id,
                slot.StartTime,
                slot.EndTime,
                slot.Window().DurationMinutes,
                slot.WristbandColor,
                slot.IsOpenOn(date),
                day.StockFor(slot),
                day.ActiveVisitorsOf(slot.Id))),
        ];
    }
}
