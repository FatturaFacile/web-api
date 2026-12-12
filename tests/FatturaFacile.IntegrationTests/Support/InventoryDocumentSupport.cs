// <copyright file="InventoryDocumentSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the HTTP tests that need the sales documents of a tenant (delivery notes and invoices) next to its inventory.
/// </summary>
public static class InventoryDocumentSupport
{
    /// <summary>
    /// Adds a delivery note with one line for each product.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="contactId">The customer.</param>
    /// <param name="number">The delivery note number.</param>
    /// <param name="productIds">The products of the lines.</param>
    /// <returns>The delivery note.</returns>
    public static Task<Guid> AddDeliveryNoteAsync(this ApiFactory factory, Guid tenantId, Guid contactId, string number, params Guid[] productIds)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(productIds);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var note = new DeliveryNote(contactId, number, new DateOnly(2026, 3, 1));
            note.AssignTenant(tenantId);
            _ = ctx.DeliveryNotes.Add(note);
            _ = await ctx.SaveChangesAsync();
            foreach (var product in productIds)
            {
                var item = new DeliveryNoteItem(note.Id, "Line of " + product, 1m, 10m, 8.1m);
                item.AssignTenant(tenantId);
                item.SetReferences(null, product);
                _ = ctx.DeliveryNoteItems.Add(item);
            }

            _ = await ctx.SaveChangesAsync();
            return note.Id;
        });
    }

    /// <summary>
    /// Adds a sales invoice.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="contactId">The customer.</param>
    /// <param name="number">The invoice number.</param>
    /// <returns>The invoice.</returns>
    public static Task<Guid> AddInvoiceAsync(this ApiFactory factory, Guid tenantId, Guid contactId, string number)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(contactId, number, InvoiceTypes.Standard, new DateOnly(2026, 3, 2), "CHF");
            invoice.AssignTenant(tenantId);
            _ = ctx.Invoices.Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>
    /// Reads the delivery records of a delivery note, ignoring the tenant filters.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="noteId">The delivery note.</param>
    /// <returns>The status and the address of each record.</returns>
    public static Task<IReadOnlyList<(string Status, string? Email, string? Error)>> SheetDeliveriesAsync(this ApiFactory factory, Guid noteId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<(string Status, string? Email, string? Error)>>(async ctx =>
        {
            var rows = await ctx.SafetyDataSheetDeliveries.IgnoreQueryFilters().Where(d => d.DeliveryNoteId == noteId).OrderBy(d => d.CreatedAt).ToListAsync();
            return [.. rows.Select(r => (r.Status, r.Email, r.Error))];
        });
    }

    /// <summary>
    /// Reads the certificate of analysis columns of a lot, ignoring the tenant filters.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lotId">The lot.</param>
    /// <returns>The stored path, name, MIME type and size, or <see langword="null"/> values when there is no file.</returns>
    public static Task<(string? Path, string? Name, string? MimeType, long? Size)> CoaOfAsync(this ApiFactory factory, Guid lotId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == lotId);
            return (lot.CoaDocumentPath, lot.CoaOriginalName, lot.CoaMimeType, lot.CoaSize);
        });
    }
}
