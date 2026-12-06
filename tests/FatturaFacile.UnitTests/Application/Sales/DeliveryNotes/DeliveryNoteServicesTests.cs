// <copyright file="DeliveryNoteServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.DeliveryNotes;

public sealed class DeliveryNoteServicesTests
{
    private readonly DeliveryNoteHarness _notes = new();

    [Fact]
    public async Task Registrar_NumbersTheNoteOnTheDocumentYearAndAppliesTheTransportData()
    {
        var contact = Guid.NewGuid();
        var order = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var transport = new DeliveryNoteTransport(warehouse, "Reso", "Box", 3, 12.5m, 10m, "DHL", "AB1", new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Unspecified), "EXW", "carrier", "DHL Express", "TRK", "Via Roma", true, "Fragile");

        var note = await _notes.Registrar.RegisterAsync(contact, new DateOnly(2027, 1, 5), order, transport, "Fallback address", "Fallback notes", CancellationToken.None);

        Assert.Equal(("DDT-2027-0001", contact, order), (note.DdtNumber, note.ContactId, note.SalesOrderId));
        Assert.Equal(("Reso", "Box", 3, 12.5m, 10m), (note.TransportReason, note.GoodsAppearance, note.PackagesCount, note.GrossWeightKg, note.NetWeightKg));
        Assert.Equal(("DHL", "AB1", "DHL Express", "TRK"), (note.CarrierName, note.CarrierLicensePlate, note.Courier, note.TrackingNumber));
        Assert.Equal(("EXW", "carrier", "Via Roma", warehouse, true, "Fragile"), (note.ShippingTerms, note.TransportBy, note.ShippingAddress, note.WarehouseId, note.ShowPrices, note.Notes));
        Assert.Same(note, Assert.Single(_notes.Notes.Added));
        Assert.Equal(DeliveryNoteStatus.Draft, note.Status);
    }

    [Fact]
    public async Task Registrar_UsesTheFallbacksAndTheDefaultsWhenTheTransportIsEmpty()
    {
        var note = await _notes.Registrar.RegisterAsync(Guid.NewGuid(), SalesFixtures.Today, null, new DeliveryNoteTransport(), "Fallback address", "Fallback notes", CancellationToken.None);

        Assert.Equal(("Fallback address", "Fallback notes", false), (note.ShippingAddress, note.Notes, note.ShowPrices));
        Assert.Equal((DeliveryNote.DefaultTransportReason, DeliveryNote.DefaultGoodsAppearance, 1), (note.TransportReason, note.GoodsAppearance, note.PackagesCount));
        Assert.Null(note.SalesOrderId);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.Registrar.RegisterAsync(Guid.NewGuid(), SalesFixtures.Today, null, null!, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task Dispatcher_IssuesTheNoteWithTheClockAndTheTenantCalendar()
    {
        var note = _notes.AddNote();

        await _notes.Dispatcher.DispatchAsync(note, CancellationToken.None);

        Assert.Equal((DeliveryNoteStatus.Issued, SalesFixtures.Now, DeliveryNoteHarness.LocalNow), (note.Status, note.ShippedAt, note.DepartureTime));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.Dispatcher.DispatchAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Dispatcher_RefusesANoteThatAlreadyLeft()
    {
        var note = _notes.AddNote(status: DeliveryNoteStatus.Issued);

        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _notes.Dispatcher.DispatchAsync(note, CancellationToken.None));
    }

    [Fact]
    public async Task LineStore_WritesTheLinesInOrderWithTheTenantOfTheNote()
    {
        var note = _notes.AddNote();
        var orderItem = Guid.NewGuid();
        var product = Guid.NewGuid();

        await _notes.NoteLines.AddAsync(
            note,
            [new DeliveryNoteLineInput(orderItem, product, "A", 2m, 10m, 22m, "PCE"), new DeliveryNoteLineInput(null, null, "B", 1m, 5m, 0m, null)],
            CancellationToken.None);

        var rows = _notes.NoteItems.Added.ToList();
        Assert.Equal(["A", "B"], rows.Select(r => r.Description));
        Assert.Equal([0, 1], rows.Select(r => r.Position));
        Assert.All(rows, r => Assert.Equal(_notes.Sales.TenantId, r.TenantId));
        Assert.Equal((orderItem, product, "PCE"), (rows[0].SalesOrderItemId, rows[0].ProductId, rows[0].Uom));
        Assert.Null(rows[1].Uom);
    }

    [Fact]
    public async Task LineStore_FallsBackToTheActiveTenantWhenTheNoteHasNone()
    {
        var note = new DeliveryNote(Guid.NewGuid(), "DDT-1", SalesFixtures.Today);

        await _notes.NoteLines.AddAsync(note, [new DeliveryNoteLineInput(null, null, "A", 1m, 1m, 0m, null)], CancellationToken.None);

        Assert.Equal(_notes.Sales.TenantId, Assert.Single(_notes.NoteItems.Added).TenantId);
    }

    [Fact]
    public async Task LineStore_ListsTheLinesByPositionAndRejectsNullArguments()
    {
        var note = _notes.AddNote();
        _ = _notes.AddNoteItem(note, "Second", 1);
        _ = _notes.AddNoteItem(note, "First", 0);
        _ = _notes.AddNoteItem(_notes.AddNote("DDT-2"), "Other", 0);

        var rows = await _notes.NoteLines.ListAsync(note.Id, CancellationToken.None);

        Assert.Equal(["First", "Second"], rows.Select(r => r.Description));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.NoteLines.AddAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.NoteLines.AddAsync(note, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Assembler_HidesThePricesOfANoteThatDoesNotShowThem()
    {
        var contact = _notes.Sales.AddContact("Acme");
        var hidden = _notes.AddNote(contact: contact.Id);
        _ = _notes.AddNoteItem(hidden, quantity: 2m, unitPrice: 7m, taxRate: 22m);

        var dto = await _notes.Assembler.AssembleAsync(hidden, withContact: true, CancellationToken.None);

        var line = Assert.Single(dto.Items!);
        Assert.Equal((2m, null, null), (line.Quantity, line.UnitPrice, line.TaxRate));
        Assert.Equal("Acme", dto.Contact!.Name);
    }

    [Fact]
    public async Task Assembler_ShowsThePricesOfANoteThatShowsThem()
    {
        var note = _notes.AddNote(showPrices: true);
        _ = _notes.AddNoteItem(note, quantity: 2m, unitPrice: 7m, taxRate: 22m);

        var dto = await _notes.Assembler.AssembleAsync(note, withContact: false, CancellationToken.None);

        var line = Assert.Single(dto.Items!);
        Assert.Equal((7m, 22m), (line.UnitPrice, line.TaxRate));
        Assert.Null(dto.Contact);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.Assembler.AssembleAsync(null!, withContact: true, CancellationToken.None));
    }

    [Fact]
    public void Assembler_SummarizesAContactOnlyWhenItIsVisible()
    {
        var contact = _notes.Sales.AddContact("Acme");

        Assert.Equal(new DeliveryNoteContactDto(contact.Id, "Acme"), DeliveryNoteAssembler.Summarize(contact));
        Assert.Null(DeliveryNoteAssembler.Summarize(null));
        Assert.Throws<ArgumentNullException>(() => _notes.Assembler.Assemble(null!, [], null));
        Assert.Throws<ArgumentNullException>(() => _notes.Assembler.Assemble(_notes.AddNote(), null!, null));
    }

    [Fact]
    public async Task Json_UsesSnakeCaseAndLeavesHiddenPricesOut()
    {
        var note = _notes.AddNote();
        _ = _notes.AddNoteItem(note);
        var hidden = DeliveryNoteJson.ToElement(await _notes.Assembler.AssembleAsync(note, withContact: false, CancellationToken.None));
        var shown = _notes.AddNote("DDT-2", showPrices: true);
        _ = _notes.AddNoteItem(shown);
        var visible = DeliveryNoteJson.ToElement(await _notes.Assembler.AssembleAsync(shown, withContact: false, CancellationToken.None));

        Assert.Equal("DDT-2026-0001", hidden.GetProperty("ddt_number").GetString());
        Assert.False(hidden.TryGetProperty("contact", out _));
        var hiddenLine = hidden.GetProperty("items")[0];
        Assert.False(hiddenLine.TryGetProperty("unit_price", out _));
        Assert.False(hiddenLine.TryGetProperty("tax_rate", out _));
        Assert.Equal("1.0000", hiddenLine.GetProperty("quantity").GetString());
        var visibleLine = visible.GetProperty("items")[0];
        Assert.Equal("100.0000", visibleLine.GetProperty("unit_price").GetString());
        Assert.Equal("22.00", visibleLine.GetProperty("tax_rate").GetString());
        Assert.Equal(JsonValueKind.Null, visible.GetProperty("gross_weight_kg").ValueKind);
        Assert.Throws<ArgumentNullException>(() => DeliveryNoteJson.ToElement(null!));
    }

    [Fact]
    public void Listing_ExposesTheStoredAttributes()
    {
        Assert.True(DeliveryNoteListing.Columns.TryGet("ddt_number", out _));
        Assert.True(DeliveryNoteListing.Columns.TryGet("shipping_status", out _));
        Assert.False(DeliveryNoteListing.Columns.TryGet("deleted_at", out _));
    }

    [Fact]
    public void LifecycleRules_DeleteOnlyADraft()
    {
        var draft = _notes.AddNote();
        var issued = _notes.AddNote("DDT-2", DeliveryNoteStatus.Issued);
        var invoiced = _notes.AddNote("DDT-3", DeliveryNoteStatus.Invoiced);

        DeliveryNoteLifecycleRules.AssertDeletable(draft);

        var unprocessable = Assert.Throws<RequestValidationException>(() => DeliveryNoteLifecycleRules.AssertDeletable(issued));
        Assert.Contains("status", unprocessable.Errors.Keys);
        _ = Assert.Throws<ForbiddenAccessException>(() => DeliveryNoteLifecycleRules.AssertDeletable(invoiced));
        Assert.Throws<ArgumentNullException>(() => DeliveryNoteLifecycleRules.AssertDeletable(null!));
    }

    [Theory]
    [InlineData(SalesOrderStatus.Confirmed, false)]
    [InlineData(SalesOrderStatus.InFulfillment, false)]
    [InlineData(SalesOrderStatus.Shipped, true)]
    [InlineData(SalesOrderStatus.Completed, true)]
    [InlineData(SalesOrderStatus.Cancelled, true)]
    public void LifecycleRules_ReturnQuantitiesOnlyToAnOpenOrder(string status, bool refused)
    {
        var order = _notes.Sales.AddOrder(status: status);

        if (refused)
        {
            _ = Assert.Throws<RequestValidationException>(() => DeliveryNoteLifecycleRules.AssertOrderOpen(order));
        }
        else
        {
            DeliveryNoteLifecycleRules.AssertOrderOpen(order);
        }

        Assert.Throws<ArgumentNullException>(() => DeliveryNoteLifecycleRules.AssertOrderOpen(null!));
    }

    [Theory]
    [InlineData(SalesOrderStatus.Confirmed, true)]
    [InlineData(SalesOrderStatus.InProduction, true)]
    [InlineData(SalesOrderStatus.InFulfillment, true)]
    [InlineData(SalesOrderStatus.Shipped, true)]
    [InlineData(SalesOrderStatus.Draft, false)]
    [InlineData(SalesOrderStatus.OnHold, false)]
    [InlineData(SalesOrderStatus.Cancelled, false)]
    public void OrderRules_DeliverOnlyConfirmedOrders(string status, bool deliverable)
    {
        var order = _notes.Sales.AddOrder(status: status);

        if (deliverable)
        {
            SalesOrderLifecycleRules.AssertDeliverable(order);
        }
        else
        {
            _ = Assert.Throws<RequestValidationException>(() => SalesOrderLifecycleRules.AssertDeliverable(order));
        }

        Assert.Throws<ArgumentNullException>(() => SalesOrderLifecycleRules.AssertDeliverable(null!));
    }
}
