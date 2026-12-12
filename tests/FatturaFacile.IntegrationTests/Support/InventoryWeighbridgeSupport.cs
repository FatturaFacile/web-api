// <copyright file="InventoryWeighbridgeSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the weighbridge HTTP tests.
/// </summary>
public static class InventoryWeighbridgeSupport
{
    /// <summary>
    /// The route of the weighbridge.
    /// </summary>
    public const string Root = InventoryTestSupport.Root + "/weighbridge";

    /// <summary>
    /// Adds a delivery note with one line.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="contactId">The customer.</param>
    /// <param name="invoiced">Whether the note is already invoiced.</param>
    /// <returns>The line.</returns>
    public static Task<Guid> AddDeliveryLineAsync(this ApiFactory factory, Guid tenantId, Guid contactId, bool invoiced = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var note = new DeliveryNote(contactId, "DDT-WB-" + Guid.NewGuid().ToString("N")[..6], new DateOnly(2026, 3, 1));
            note.AssignTenant(tenantId);
            if (invoiced)
            {
                note.ChangeStatus(DeliveryNoteStatus.Issued);
                note.ChangeStatus(DeliveryNoteStatus.Invoiced);
            }

            _ = ctx.DeliveryNotes.Add(note);
            _ = await ctx.SaveChangesAsync();
            var line = new DeliveryNoteItem(note.Id, "Gravel", 1m, 10m, 8.1m);
            line.AssignTenant(tenantId);
            _ = ctx.DeliveryNoteItems.Add(line);
            _ = await ctx.SaveChangesAsync();
            return line.Id;
        });
    }

    /// <summary>
    /// Reads the quantity and the unit of a delivery note line.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lineId">The line.</param>
    /// <returns>The quantity, the unit and the ticket the line was weighed on.</returns>
    public static Task<(decimal Quantity, string? Uom, Guid? Ticket)> DeliveryLineAsync(this ApiFactory factory, Guid lineId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var line = await ctx.DeliveryNoteItems.IgnoreQueryFilters().FirstAsync(i => i.Id == lineId);
            return (line.Quantity, line.Uom, line.WeighbridgeTicketId);
        });
    }
}
