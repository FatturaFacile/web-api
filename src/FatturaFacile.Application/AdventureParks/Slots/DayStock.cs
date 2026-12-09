// <copyright file="DayStock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// What the stock of a day is computed from: the harnesses of the park, the tickets that hold some and the buffer.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Harnesses">The harnesses of the bookable sizes.</param>
/// <param name="Tickets">The tickets of the day that hold harnesses.</param>
/// <param name="BufferMinutes">The minutes the harnesses are held before and after a slot.</param>
public sealed record DayStock(DateOnly Date, IReadOnlyList<PpeAsset> Harnesses, IReadOnlyList<ActiveTicket> Tickets, int BufferMinutes)
{
    private static readonly string[] ActiveStatuses = [TicketStatuses.Equipped, TicketStatuses.OnCourse];

    /// <summary>
    /// Gets the stock of a slot: the harnesses of each size that are in the park and valid on the day, minus those held by the
    /// tickets of the slots that overlap [start - buffer, end + buffer] of the slot.
    /// </summary>
    /// <param name="slot">The slot.</param>
    /// <returns>The stock by bookable size.</returns>
    public IReadOnlyDictionary<string, SizeStockDto> StockFor(SlotTemplate slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        var window = slot.Window();
        var booked = AdventureParksDefaults.BookableSizes.ToDictionary(size => size, _ => 0, StringComparer.Ordinal);
        foreach (var active in Tickets.Where(t => window.OverlapsWithBuffer(t.Ticket.Window(), BufferMinutes)))
        {
            foreach (var line in active.Lines.Where(l => booked.ContainsKey(l.Size)))
            {
                booked[line.Size] += line.Quantity;
            }
        }

        var stock = new Dictionary<string, SizeStockDto>(StringComparer.Ordinal);
        foreach (var size in AdventureParksDefaults.BookableSizes)
        {
            var total = Harnesses.Count(h => string.Equals(h.Size, size, StringComparison.Ordinal) && h.CountsAsStockOn(Date));
            stock[size] = new SizeStockDto(total, booked[size], Math.Max(0, total - booked[size]));
        }

        return stock;
    }

    /// <summary>Gets the people of a slot who are equipped or on the course.</summary>
    /// <param name="slotId">The slot.</param>
    /// <returns>The number of people.</returns>
    public int ActiveVisitorsOf(Guid slotId) =>
        Tickets
            .Where(t => t.Ticket.SlotTemplateId == slotId && ActiveStatuses.Contains(t.Ticket.Status, StringComparer.Ordinal))
            .Sum(t => t.Ticket.Headcount);
}
