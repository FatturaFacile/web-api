// <copyright file="DeliveryNoteHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.CustomFields;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.DeliveryNotes;

public sealed class DeliveryNoteHandlersTests
{
    private readonly DeliveryNoteHarness _notes = new();

    [Fact]
    public async Task List_ReturnsTheNewestNotesFirstWithTheContact()
    {
        var acme = _notes.Sales.AddContact("Acme");
        _ = _notes.AddNote("DDT-1", contact: acme.Id, date: new DateOnly(2026, 1, 1));
        _ = _notes.AddNote("DDT-2", contact: acme.Id, date: new DateOnly(2026, 3, 1));

        var result = await CreateListHandler().Handle(new ListDeliveryNotesQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal(["DDT-2", "DDT-1"], rows.Select(n => n.DdtNumber));
        Assert.All(rows, n => Assert.Equal("Acme", n.Contact!.Name));
        Assert.All(rows, n => Assert.Null(n.Items));
    }

    [Fact]
    public async Task List_WithoutAVisibleContactOmitsTheSummary()
    {
        _ = _notes.AddNote("DDT-1");

        var result = await CreateListHandler().Handle(new ListDeliveryNotesQuery(GridRequest.Default), CancellationToken.None);

        Assert.Null(Assert.Single(result.Page!.Items).Contact);
    }

    [Fact]
    public async Task List_Billable_KeepsOnlyTheIssuedNotes()
    {
        _ = _notes.AddNote("DDT-1");
        _ = _notes.AddNote("DDT-2", DeliveryNoteStatus.Issued);
        _ = _notes.AddNote("DDT-3", DeliveryNoteStatus.Invoiced);
        var handler = CreateListHandler();

        var billable = await handler.Handle(new ListDeliveryNotesQuery(GridRequest.Default, Billable: true), CancellationToken.None);
        var all = await handler.Handle(new ListDeliveryNotesQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["DDT-2"], billable.Page!.Items.Select(n => n.DdtNumber));
        Assert.Equal(3, all.Page!.Total);
    }

    [Fact]
    public async Task List_AppliesTheGridPaginationSortAndColumnValues()
    {
        for (var index = 0; index < 5; index++)
        {
            _ = _notes.AddNote("DDT-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture), index % 2 == 0 ? DeliveryNoteStatus.Draft : DeliveryNoteStatus.Issued);
        }

        var handler = CreateListHandler();

        var page = await handler.Handle(new ListDeliveryNotesQuery(new GridRequest(page: 2, perPage: 2) { SortBy = "ddt_number", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await handler.Handle(new ListDeliveryNotesQuery(GridRequest.Parse([new("grid_values", ["status"])])), CancellationToken.None);

        Assert.Equal(["DDT-2", "DDT-1"], page.Page!.Items.Select(n => n.DdtNumber));
        Assert.Equal(5, page.Page.Total);
        Assert.True(values.IsValues);
        Assert.Equal(2, values.Values!.Values.Count);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Get_ReturnsTheNoteWithItsContactAndLines()
    {
        var acme = _notes.Sales.AddContact("Acme");
        var note = _notes.AddNote(contact: acme.Id, showPrices: true);
        _ = _notes.AddNoteItem(note, "Widget");
        var handler = new GetDeliveryNoteQueryHandler(_notes.Notes, _notes.Assembler);

        var dto = await handler.Handle(new GetDeliveryNoteQuery(note.Id), CancellationToken.None);

        Assert.Equal(note.Id, dto.Id);
        Assert.Equal("Acme", dto.Contact!.Name);
        Assert.Equal("Widget", Assert.Single(dto.Items!).Description);
    }

    [Fact]
    public async Task Get_OfAnUnknownNote_IsNotFound()
    {
        var handler = new GetDeliveryNoteQueryHandler(_notes.Notes, _notes.Assembler);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetDeliveryNoteQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_ADraftNote_GivesTheQuantitiesBackToTheOrderLines()
    {
        var order = _notes.ConfirmedOrderWithLines(5m, 2m);
        var first = _notes.Sales.Items.Items[0];
        var second = _notes.Sales.Items.Items[1];
        first.SetFulfillment(3m, 0m, 0m);
        second.SetFulfillment(2m, 0m, 0m);
        order.RecordDelivery([first, second]);
        var note = _notes.AddNote(order: order.Id);
        _ = _notes.AddNoteItem(note, "A", 0, 3m, orderItem: first.Id);
        _ = _notes.AddNoteItem(note, "B", 1, 2m, orderItem: second.Id);
        _ = _notes.AddNoteItem(note, "Free", 2, 1m);

        var result = await CreateDeleteHandler().Handle(new DeleteDeliveryNoteCommand(note.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Empty(_notes.Notes.Items);
        Assert.Empty(_notes.NoteItems.Items);
        Assert.Equal((0m, 0m), (first.QuantityDelivered, second.QuantityDelivered));
        Assert.Equal(SalesOrder.FulfillmentUnfulfilled, order.FulfillmentStatus);
        _notes.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_ADraftNote_KeepsThePartialFulfillmentWhenOtherNotesRemain()
    {
        var order = _notes.ConfirmedOrderWithLines(5m);
        var line = _notes.Sales.Items.Items[0];
        line.SetFulfillment(4m, 0m, 0m);
        order.RecordDelivery([line]);
        var note = _notes.AddNote(order: order.Id);
        _ = _notes.AddNoteItem(note, quantity: 1m, orderItem: line.Id);

        _ = await CreateDeleteHandler().Handle(new DeleteDeliveryNoteCommand(note.Id), CancellationToken.None);

        Assert.Equal((3m, SalesOrder.FulfillmentPartial), (line.QuantityDelivered, order.FulfillmentStatus));
    }

    [Fact]
    public async Task Delete_NeverGoesBelowZeroAndIgnoresMissingOrderLines()
    {
        var order = _notes.ConfirmedOrderWithLines(5m);
        var line = _notes.Sales.Items.Items[0];
        var note = _notes.AddNote(order: order.Id);
        _ = _notes.AddNoteItem(note, quantity: 2m, orderItem: line.Id);
        _ = _notes.AddNoteItem(note, "Gone", 1, 1m, orderItem: Guid.NewGuid());

        _ = await CreateDeleteHandler().Handle(new DeleteDeliveryNoteCommand(note.Id), CancellationToken.None);

        Assert.Equal(0m, line.QuantityDelivered);
        Assert.Empty(_notes.Notes.Items);
    }

    [Fact]
    public async Task Delete_ANoteWithoutAnOrderOrWithAMissingOrder_IsDeletedAlone()
    {
        var standalone = _notes.AddNote("DDT-1");
        var orphan = _notes.AddNote("DDT-2", order: Guid.NewGuid());
        var handler = CreateDeleteHandler();

        _ = await handler.Handle(new DeleteDeliveryNoteCommand(standalone.Id), CancellationToken.None);
        _ = await handler.Handle(new DeleteDeliveryNoteCommand(orphan.Id), CancellationToken.None);

        Assert.Empty(_notes.Notes.Items);
    }

    [Fact]
    public async Task Delete_AnIssuedNote_IsRefused()
    {
        var note = _notes.AddNote(status: DeliveryNoteStatus.Issued);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateDeleteHandler().Handle(new DeleteDeliveryNoteCommand(note.Id), CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
        Assert.Single(_notes.Notes.Items);
    }

    [Fact]
    public async Task Delete_AnInvoicedNote_IsForbidden()
    {
        var note = _notes.AddNote(status: DeliveryNoteStatus.Invoiced);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateDeleteHandler().Handle(new DeleteDeliveryNoteCommand(note.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_WhenTheOrderIsShipped_IsRefusedAndKeepsTheNote()
    {
        var order = _notes.Sales.AddOrder(status: SalesOrderStatus.Shipped);
        var note = _notes.AddNote(order: order.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateDeleteHandler().Handle(new DeleteDeliveryNoteCommand(note.Id), CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
        Assert.Single(_notes.Notes.Items);
    }

    [Fact]
    public async Task Delete_OfAnUnknownNote_IsNotFound()
    {
        var handler = CreateDeleteHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteDeliveryNoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ConvertOrder_ShipsTheOrderSavesAndAnswersTheNoteWithItsLinesButNoContact()
    {
        var order = _notes.ConfirmedOrderWithLines(2m);
        var handler = CreateConvertHandler();

        var dto = await handler.Handle(new ConvertSalesOrderToDeliveryNoteCommand(order.Id, null, new DeliveryNoteTransport(ShowPrices: true)), CancellationToken.None);

        Assert.Equal((DeliveryNoteStatus.Issued, order.Id), (dto.Status, dto.SalesOrderId));
        Assert.Null(dto.Contact);
        Assert.Equal(10m, Assert.Single(dto.Items!).UnitPrice);
        Assert.Equal(SalesOrderStatus.Shipped, order.Status);
        _notes.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConvertOrder_OfAnUnknownOrder_IsNotFound()
    {
        var handler = CreateConvertHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ConvertSalesOrderToDeliveryNoteCommand(Guid.NewGuid(), null, new DeliveryNoteTransport()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private ListDeliveryNotesQueryHandler CreateListHandler() =>
        new(_notes.Notes, _notes.Sales.Contacts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create(), CustomFieldSearchStub.Create());

    private DeleteDeliveryNoteCommandHandler CreateDeleteHandler() =>
        new(_notes.Notes, _notes.NoteLines, _notes.NoteItems, _notes.Sales.Orders, _notes.Sales.Lines, _notes.Sales.Items, _notes.Sales.UnitOfWork.Object);

    private ConvertSalesOrderToDeliveryNoteCommandHandler CreateConvertHandler() =>
        new(_notes.Sales.Orders, _notes.Shipper, _notes.Assembler, _notes.Sales.UnitOfWork.Object);
}
