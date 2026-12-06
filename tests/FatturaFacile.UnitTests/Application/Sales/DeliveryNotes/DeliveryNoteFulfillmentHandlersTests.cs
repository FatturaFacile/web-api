// <copyright file="DeliveryNoteFulfillmentHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.DeliveryNotes;

public sealed class DeliveryNoteFulfillmentHandlersTests
{
    private readonly DeliveryNoteHarness _notes = new();

    [Fact]
    public async Task CreateDraft_LeavesTheNoteADraftAndAddsUpTheQuantityOfARepeatedLine()
    {
        var order = _notes.ConfirmedOrderWithLines(5m, 2m);
        var first = _notes.Sales.Items.Items[0];
        var command = new CreateDraftDeliveryNoteCommand(
            order.Id,
            [new DraftDeliveryNoteLine(first.Id, 1m), new DraftDeliveryNoteLine(first.Id, 2m)],
            new DeliveryNoteTransport(CarrierName: "DHL"));

        var dto = await CreateDraftHandler().Handle(command, CancellationToken.None);

        var note = Assert.Single(_notes.Notes.Added);
        Assert.Equal((DeliveryNoteStatus.Draft, DeliveryShippingStatus.Draft), (note.Status, note.ShippingStatus));
        Assert.Null(note.ShippedAt);
        Assert.Equal(note.Id, dto.Id);
        Assert.Equal(3m, Assert.Single(_notes.NoteItems.Added).Quantity);
        Assert.Equal(3m, first.QuantityDelivered);
        Assert.Equal(SalesOrderStatus.InFulfillment, order.Status);
        _notes.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateDraft_RefusesALineThatIsNotOfTheOrderAndAQuantityOverTheOpenOne()
    {
        var order = _notes.ConfirmedOrderWithLines(5m);
        var handler = CreateDraftHandler();

        var foreign = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(
            new CreateDraftDeliveryNoteCommand(order.Id, [new DraftDeliveryNoteLine(Guid.NewGuid(), 1m)], new DeliveryNoteTransport()),
            CancellationToken.None));
        var excess = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(
            new CreateDraftDeliveryNoteCommand(order.Id, [new DraftDeliveryNoteLine(_notes.Sales.Items.Items[0].Id, 6m)], new DeliveryNoteTransport()),
            CancellationToken.None));

        Assert.True(foreign.Errors.ContainsKey("items.0.sales_order_item_id"));
        Assert.True(excess.Errors.ContainsKey("lines"));
        Assert.Empty(_notes.Notes.Added);
    }

    [Fact]
    public async Task CreateDraft_RefusesAnUnknownOrderAndANullRequest()
    {
        var handler = CreateDraftHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(
            new CreateDraftDeliveryNoteCommand(Guid.NewGuid(), [new DraftDeliveryNoteLine(Guid.NewGuid(), 1m)], new DeliveryNoteTransport()),
            CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Validator_AcceptsACompleteRequest()
    {
        var order = _notes.ConfirmedOrderWithLines(1m);
        var warehouse = new Warehouse("MAIN", "Main");
        var validator = CreateValidator(warehouse);
        var command = new CreateDraftDeliveryNoteCommand(
            order.Id,
            [new DraftDeliveryNoteLine(Guid.NewGuid(), 1.5m)],
            new DeliveryNoteTransport(WarehouseId: warehouse.Id, PackagesCount: 2, TransportBy: "carrier"));

        Assert.True((await validator.ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Validator_ReportsTheMissingOrderItemsAndTheirFields()
    {
        var validator = CreateValidator();

        var empty = await validator.ValidateAsync(new CreateDraftDeliveryNoteCommand(null, null, new DeliveryNoteTransport()));
        var noItems = await validator.ValidateAsync(new CreateDraftDeliveryNoteCommand(Guid.NewGuid(), [], new DeliveryNoteTransport()));
        var incomplete = await validator.ValidateAsync(new CreateDraftDeliveryNoteCommand(
            _notes.ConfirmedOrderWithLines(1m).Id,
            [new DraftDeliveryNoteLine(null, null), new DraftDeliveryNoteLine(Guid.NewGuid(), 0m), new DraftDeliveryNoteLine(Guid.NewGuid(), 1.00001m)],
            new DeliveryNoteTransport(WarehouseId: Guid.NewGuid(), TransportBy: "drone")));

        Assert.Equal(["sales_order_id", "items"], Names(empty));
        Assert.Contains("sales_order_id", Names(noItems));
        Assert.Contains("items", Names(noItems));
        var names = Names(incomplete);
        Assert.Contains("items.0.sales_order_item_id", names);
        Assert.Contains("items.0.quantity", names);
        Assert.Contains("items.1.quantity", names);
        Assert.Contains("items.2.quantity", names);
        Assert.Contains("transport_by", names);
        Assert.Contains("warehouse_id", names);
    }

    [Fact]
    public async Task Dispatch_IssuesADraftAndRecordsIt()
    {
        var note = _notes.AddNote();

        var dto = await DispatchHandler().Handle(new DispatchDeliveryNoteCommand(note.Id), CancellationToken.None);

        Assert.Equal((DeliveryNoteStatus.Issued, DeliveryShippingStatus.Dispatched), (note.Status, note.ShippingStatus));
        Assert.Equal(SalesFixtures.Now, note.ShippedAt);
        Assert.Equal(DeliveryShippingStatus.Dispatched, dto.ShippingStatus);
        _notes.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.DeliveryNote, note.Id, "dispatched", null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Dispatch_RefusesAnIssuedNoteAnUnknownNoteAndANullRequest()
    {
        var issued = _notes.AddNote(status: DeliveryNoteStatus.Issued);
        var handler = DispatchHandler();

        var again = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new DispatchDeliveryNoteCommand(issued.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DispatchDeliveryNoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.True(again.Errors.ContainsKey("status"));
    }

    [Fact]
    public async Task Confirm_MarksADispatchedNoteDeliveredAndRepeatingItKeepsTheFirstTime()
    {
        var note = _notes.AddNote(status: DeliveryNoteStatus.Issued);
        var handler = ConfirmHandler();

        var dto = await handler.Handle(new ConfirmDeliveryNoteCommand(note.Id), CancellationToken.None);
        var first = note.DeliveredAt;
        _ = await handler.Handle(new ConfirmDeliveryNoteCommand(note.Id), CancellationToken.None);

        Assert.Equal(DeliveryShippingStatus.Delivered, dto.ShippingStatus);
        Assert.Equal(SalesFixtures.Now, first);
        Assert.Equal(first, note.DeliveredAt);
        _notes.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.DeliveryNote, note.Id, "delivered", null, It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Confirm_RefusesADraftAnUnknownNoteAndANullRequest()
    {
        var draft = _notes.AddNote();
        var handler = ConfirmHandler();

        var notDispatched = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ConfirmDeliveryNoteCommand(draft.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ConfirmDeliveryNoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.True(notDispatched.Errors.ContainsKey("status"));
    }

    [Fact]
    public void Rules_RefuseNull()
    {
        Assert.Throws<ArgumentNullException>(() => DeliveryNoteLifecycleRules.AssertDispatchable(null!));
        Assert.Throws<ArgumentNullException>(() => DeliveryNoteLifecycleRules.AssertConfirmable(null!));
    }

    [Fact]
    public async Task Shipper_CreateDraft_RefusesNulls()
    {
        var order = _notes.ConfirmedOrderWithLines(1m);

        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.Shipper.CreateDraftAsync(null!, null, new DeliveryNoteTransport(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.Shipper.CreateDraftAsync(order, null, null!, CancellationToken.None));
    }

    private static string[] Names(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct()];

    private CreateDraftDeliveryNoteCommandValidator CreateValidator(params Warehouse[] warehouses) =>
        new(_notes.Sales.Orders, new InMemoryRepository<Warehouse>(warehouses));

    private CreateDraftDeliveryNoteCommandHandler CreateDraftHandler() =>
        new(_notes.Sales.Orders, _notes.Shipper, _notes.Assembler, _notes.Sales.UnitOfWork.Object);

    private DispatchDeliveryNoteCommandHandler DispatchHandler() =>
        new(_notes.Notes, _notes.Dispatcher, _notes.Sales.Events.Object, _notes.Assembler, _notes.Sales.UnitOfWork.Object);

    private ConfirmDeliveryNoteCommandHandler ConfirmHandler() =>
        new(_notes.Notes, _notes.Sales.Events.Object, _notes.Sales.Clock.Object, _notes.Assembler, _notes.Sales.UnitOfWork.Object);
}
