// <copyright file="DeliveryNotePersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class DeliveryNotePersistenceTests
{
    [Fact]
    public async Task Entities_MapToTheExpectedTablesAndColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            var notes = ctx.Model.FindEntityType(typeof(DeliveryNote))!;
            Assert.Equal("delivery_notes", notes.GetTableName());
            Assert.Equal("ddt_number", notes.FindProperty(nameof(DeliveryNote.DdtNumber))!.GetColumnName());
            Assert.Equal("sales_order_id", notes.FindProperty(nameof(DeliveryNote.SalesOrderId))!.GetColumnName());
            Assert.Equal("shipping_status", notes.FindProperty(nameof(DeliveryNote.ShippingStatus))!.GetColumnName());
            Assert.Equal("gross_weight_kg", notes.FindProperty(nameof(DeliveryNote.GrossWeightKg))!.GetColumnName());
            var items = ctx.Model.FindEntityType(typeof(DeliveryNoteItem))!;
            Assert.Equal("delivery_note_items", items.GetTableName());
            Assert.Equal("delivery_note_id", items.FindProperty(nameof(DeliveryNoteItem.DeliveryNoteId))!.GetColumnName());
            Assert.Equal("sales_order_item_id", items.FindProperty(nameof(DeliveryNoteItem.SalesOrderItemId))!.GetColumnName());
            Assert.Equal("invoiced_quantity", items.FindProperty(nameof(DeliveryNoteItem.InvoicedQuantity))!.GetColumnName());
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task NotesAndLines_AreStoredPerTenantAndSoftDeleted()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var noteId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
            contact.AssignTenant(tenantA);
            ctx.Contacts.Add(contact);
            var note = new DeliveryNote(contact.Id, "DDT-2026-0001", new DateOnly(2026, 1, 1));
            note.AssignTenant(tenantA);
            note.SetTransportDetails("Reso", "Box", 3);
            note.SetWeights(12.5m, 10.125m);
            note.SetCarrier("DHL", "AB123CD", "Express", "TRK-1");
            note.SetShipping(new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Unspecified), "EXW", "carrier", "Via Roma 1", Guid.NewGuid());
            note.Issue(new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Unspecified));
            var item = new DeliveryNoteItem(note.Id, "Widget", 2m, 10.5m, 22m);
            item.AssignTenant(tenantA);
            item.SetUom("PCE");
            ctx.DeliveryNotes.Add(note);
            ctx.DeliveryNoteItems.Add(item);
            _ = await ctx.SaveChangesAsync();
            noteId = note.Id;
        });

        var visible = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.DeliveryNotes.CountAsync());
        var hidden = await db.InTenantAsync(tenantB, async (ctx, _) => await ctx.DeliveryNotes.CountAsync() + await ctx.DeliveryNoteItems.CountAsync());
        var reloaded = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.DeliveryNotes.SingleAsync(n => n.Id == noteId));
        var line = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.DeliveryNoteItems.SingleAsync(i => i.DeliveryNoteId == noteId));
        var deleted = await db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            ctx.DeliveryNotes.Remove(await ctx.DeliveryNotes.SingleAsync());
            var saved = await ctx.SaveChangesAsync();
            return (saved, await ctx.DeliveryNotes.CountAsync());
        });

        Assert.Equal(1, visible);
        Assert.Equal(0, hidden);
        Assert.Equal((DeliveryNoteStatus.Issued, DeliveryShippingStatus.Dispatched, 3, 12.5m, 10.125m), (reloaded.Status, reloaded.ShippingStatus, reloaded.PackagesCount, reloaded.GrossWeightKg, reloaded.NetWeightKg));
        Assert.Equal(("DHL", "carrier", "Reso"), (reloaded.CarrierName, reloaded.TransportBy, reloaded.TransportReason));
        Assert.Equal((10.5m, "PCE", 0m), (line.UnitPrice, line.Uom, line.InvoicedQuantity));
        Assert.Equal((1, 0), deleted);
    }
}
