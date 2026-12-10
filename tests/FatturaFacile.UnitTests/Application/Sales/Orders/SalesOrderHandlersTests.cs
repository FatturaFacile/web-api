// <copyright file="SalesOrderHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Orders;

public sealed class SalesOrderHandlersTests
{
    private readonly SalesOrderHarness _sales = new();
    private readonly PricingEngineHarness _pricing = new();

    [Fact]
    public async Task Save_Create_NumbersTheOrderStoresItsLinesAndRecordsTheEvent()
    {
        var contact = _sales.AddContact("Acme");
        var command = new SaveSalesOrderCommand
        {
            ContactId = Set<Guid?>(contact.Id),
            Date = Set<DateOnly?>(new DateOnly(2026, 3, 1)),
            Currency = Set<string?>("CHF"),
            DueDate = Set<DateOnly?>(new DateOnly(2026, 4, 1)),
            Notes = Set<string?>("note"),
            Incoterm = Set<string?>("DAP"),
            IncotermPlace = Set<string?>("Zurich"),
            Items = Set<IReadOnlyList<SalesOrderLineInput>?>([SalesOrderHarness.Line(quantity: 2m, unitPrice: 10m, taxRate: 0m)]),
        };

        var dto = await _sales.SaveHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_sales.Orders.Added);
        Assert.Equal("SO-2026-0001", stored.OrderNumber);
        Assert.Equal(SalesOrderStatus.Draft, stored.Status);
        Assert.Equal(("CHF", 20m), (stored.Currency, stored.TotalNet));
        Assert.Equal(("note", "DAP", "Zurich", new DateOnly(2026, 4, 1)), (stored.Notes, stored.Incoterm, stored.IncotermPlace, stored.DueDate));
        Assert.Equal(stored.Id, dto.Id);
        _sales.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.SalesOrderCreated, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Single(dto.Items!);
        Assert.Equal("Acme", dto.Contact!.Name);
        Assert.Empty(dto.Holds);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, stored.Id, "created", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Create_WithAStatusStoresTheStatus()
    {
        var dto = await _sales.SaveHandler().Handle(ValidCreate(SalesOrderStatus.InProduction), CancellationToken.None);

        Assert.Equal(SalesOrderStatus.InProduction, dto.Status);
        Assert.Null(dto.ConfirmedAt);
    }

    [Fact]
    public async Task Save_Create_AsConfirmedConfirmsTheOrder()
    {
        var dto = await _sales.SaveHandler().Handle(ValidCreate(SalesOrderStatus.Confirmed), CancellationToken.None);

        var stored = _sales.Orders.Added.Single();
        Assert.Equal(SalesOrderStatus.Confirmed, dto.Status);
        Assert.Equal(SalesFixtures.Now, stored.ConfirmedAt);
        Assert.Equal(CreditStatuses.OrderApproved, stored.CreditStatus);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, stored.Id, "confirmed", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Create_ComputesTheTotalsPerTaxRate()
    {
        var command = ValidCreate(status: null) with
        {
            Items = Set<IReadOnlyList<SalesOrderLineInput>?>(
            [
                SalesOrderHarness.Line(quantity: 2m, unitPrice: 50m, taxRate: 22m),
                SalesOrderHarness.Line(quantity: 1m, unitPrice: 100m, taxRate: 10m, discount: 10m),
            ]),
        };

        var dto = await _sales.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((190m, 31m, 221m), (dto.TotalNet, dto.TotalTax, dto.TotalGross));
        Assert.Equal(10m, dto.DiscountAmount);
        Assert.Equal(200m, dto.Subtotal);
        Assert.Equal([0, 1], _sales.Items.Added.Select(i => i.Position));
    }

    [Fact]
    public async Task Save_Update_ChangesTheSuppliedFieldsAndReplacesTheLines()
    {
        var order = _sales.AddOrder();
        _ = _sales.AddItem(order, "Old");
        var contact = _sales.AddContact("Acme");
        var command = new SaveSalesOrderCommand(order.Id)
        {
            ContactId = Set<Guid?>(contact.Id),
            Date = Set<DateOnly?>(new DateOnly(2026, 7, 1)),
            Currency = Set<string?>("USD"),
            DueDate = Set<DateOnly?>(new DateOnly(2026, 8, 1)),
            Notes = Set<string?>("n"),
            Incoterm = Set<string?>("FOB"),
            Items = Set<IReadOnlyList<SalesOrderLineInput>?>([SalesOrderHarness.Line(taxRate: 0m, description: "New")]),
        };

        _ = await _sales.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(["New"], _sales.Items.Items.Select(i => i.Description));
        _sales.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.SalesOrderCreated, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Equal((contact.Id, new DateOnly(2026, 7, 1), "USD", new DateOnly(2026, 8, 1)), (order.ContactId, order.Date, order.Currency, order.DueDate));
        Assert.Equal(("n", "FOB"), (order.Notes, order.Incoterm));
        Assert.Equal(100m, order.TotalNet);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "updated", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Update_KeepsTheIncotermWhenOnlyThePlaceChanges()
    {
        var order = _sales.AddOrder();
        order.SetIncoterm("DAP", "Zurich");

        _ = await _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id) { IncotermPlace = Set<string?>("Basel") }, CancellationToken.None);
        _ = await _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id) { Incoterm = Set<string?>(null) }, CancellationToken.None);

        Assert.Null(order.Incoterm);
        Assert.Equal("Basel", order.IncotermPlace);
    }

    [Fact]
    public async Task Save_Update_WithoutFieldsOnlyRecordsTheEvent()
    {
        var order = _sales.AddOrder();
        order.SetNotes("keep");

        _ = await _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal(("keep", SalesOrderStatus.Draft), (order.Notes, order.Status));
        Assert.Empty(_sales.Items.Added);
    }

    [Fact]
    public async Task Save_Update_ChangesTheStatusAlongTheTransitionTable()
    {
        var order = _sales.AddOrder();

        var dto = await _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id) { Status = Set<string?>(SalesOrderStatus.Shipped) }, CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Shipped, dto.Status);
    }

    [Fact]
    public async Task Save_Update_RepeatingTheCurrentStatusChangesNothing()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);

        _ = await _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id) { Status = Set<string?>(SalesOrderStatus.Confirmed) }, CancellationToken.None);

        Assert.Null(order.ConfirmedAt);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "confirmed", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Save_Update_ToConfirmedConfirmsTheOrder()
    {
        var order = _sales.AddOrder();

        var dto = await _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id) { Status = Set<string?>(SalesOrderStatus.Confirmed) }, CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Confirmed, dto.Status);
        Assert.Equal(SalesFixtures.Now, order.ConfirmedAt);
    }

    [Fact]
    public async Task Save_Update_ToConfirmedFromOnHoldIsRefused()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.OnHold);

        var error = await Assert.ThrowsAsync<RequestValidationException>(
            () => _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id) { Status = Set<string?>(SalesOrderStatus.Confirmed) }, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("status"));
        Assert.Equal(SalesOrderStatus.OnHold, order.Status);
    }

    [Fact]
    public async Task Save_Update_ToCancelledCancelsTheOrderWithTheApiReason()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);

        var dto = await _sales.SaveHandler().Handle(new SaveSalesOrderCommand(order.Id) { Status = Set<string?>(SalesOrderStatus.Cancelled) }, CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Cancelled, dto.Status);
        Assert.Equal($"Cancellation reason: {SaveSalesOrderCommandHandler.CancelledFromApiReason}", order.Notes);
        Assert.Equal(SalesOrder.InventoryReleased, order.InventoryStatus);
    }

    [Fact]
    public async Task Save_Update_RefusesAnInvalidTransitionBeforeChangingAnything()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Completed);
        _ = _sales.AddItem(order, "Keep");
        var command = new SaveSalesOrderCommand(order.Id)
        {
            Status = Set<string?>(SalesOrderStatus.Confirmed),
            Notes = Set<string?>("changed"),
            Items = Set<IReadOnlyList<SalesOrderLineInput>?>([SalesOrderHarness.Line()]),
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _sales.SaveHandler().Handle(command, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("status"));
        Assert.Null(order.Notes);
        Assert.Equal(["Keep"], _sales.Items.Items.Select(i => i.Description));
    }

    [Theory]
    [InlineData(SalesOrderStatus.Shipped)]
    [InlineData(SalesOrderStatus.Completed)]
    [InlineData(SalesOrderStatus.Cancelled)]
    [InlineData(SalesOrderStatus.Rejected)]
    public async Task Save_Update_ReplacingTheLinesOfAClosedOrderIsRefused(string status)
    {
        var order = _sales.AddOrder(status: status);
        var command = new SaveSalesOrderCommand(order.Id) { Items = Set<IReadOnlyList<SalesOrderLineInput>?>([SalesOrderHarness.Line()]) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _sales.SaveHandler().Handle(command, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("items"));
    }

    [Theory]
    [InlineData(1, 0, 0)]
    [InlineData(0, 1, 0)]
    [InlineData(0, 0, 1)]
    public async Task Save_Update_ReplacingLinesThatMovedIsRefused(int delivered, int reserved, int invoiced)
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = _sales.AddItem(order, delivered: delivered, reserved: reserved, invoiced: invoiced);
        var command = new SaveSalesOrderCommand(order.Id) { Items = Set<IReadOnlyList<SalesOrderLineInput>?>([SalesOrderHarness.Line()]) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _sales.SaveHandler().Handle(command, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("items"));
        Assert.Single(_sales.Items.Items);
    }

    [Fact]
    public async Task Save_Update_OfAnUnknownOrderIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(
            () => _sales.SaveHandler().Handle(new SaveSalesOrderCommand(Guid.NewGuid()) { Notes = Set<string?>("x") }, CancellationToken.None));

    [Fact]
    public async Task Save_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.SaveHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Get_ReturnsTheOrderWithItsContactAndLinesInOrder()
    {
        var contact = _sales.AddContact("Acme");
        var order = _sales.AddOrder(contact: contact.Id);
        _ = _sales.AddItem(order, "Second", position: 1);
        _ = _sales.AddItem(order, "First", position: 0);
        var handler = new GetSalesOrderQueryHandler(_sales.Orders, _sales.Assembler);

        var dto = await handler.Handle(new GetSalesOrderQuery(order.Id), CancellationToken.None);

        Assert.Equal("Acme", dto.Contact!.Name);
        Assert.Equal(["First", "Second"], dto.Items!.Select(i => i.Description));
        Assert.Null(dto.ItemsCount);
        Assert.Null(dto.CreditHoldId);
    }

    [Fact]
    public async Task Get_WithoutAVisibleContactOmitsTheSummary()
    {
        var order = _sales.AddOrder();
        var handler = new GetSalesOrderQueryHandler(_sales.Orders, _sales.Assembler);

        var dto = await handler.Handle(new GetSalesOrderQuery(order.Id), CancellationToken.None);

        Assert.Null(dto.Contact);
    }

    [Fact]
    public async Task Get_OfAnUnknownOrderIsNotFound()
    {
        var handler = new GetSalesOrderQueryHandler(_sales.Orders, _sales.Assembler);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSalesOrderQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Get_NullRequest_Throws()
    {
        var handler = new GetSalesOrderQueryHandler(_sales.Orders, _sales.Assembler);

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesTheOrder()
    {
        var order = _sales.AddOrder();
        _ = _sales.AddItem(order);

        var result = await CreateDeleteHandler().Handle(new DeleteSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Empty(_sales.Orders.Items);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    public async Task Delete_OfAnOrderWithDeliveredOrInvoicedQuantitiesIsRefused(int delivered, int invoiced)
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = _sales.AddItem(order, delivered: delivered, invoiced: invoiced);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateDeleteHandler().Handle(new DeleteSalesOrderCommand(order.Id), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("order"));
        Assert.Single(_sales.Orders.Items);
    }

    [Fact]
    public async Task Delete_OfAnOrderWithOnlyReservedStockIsAllowed()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = _sales.AddItem(order, reserved: 1m);

        var result = await CreateDeleteHandler().Handle(new DeleteSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task Delete_OfAnUnknownOrderIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateDeleteHandler().Handle(new DeleteSalesOrderCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Delete_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateDeleteHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Confirm_ConfirmsTheOrderAndRecordsTheEvent()
    {
        var order = _sales.AddOrder();
        _ = _sales.AddItem(order);

        var dto = await CreateConfirmHandler().Handle(new ConfirmSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Confirmed, dto.Status);
        Assert.Equal(CreditStatuses.OrderApproved, dto.CreditStatus);
        Assert.Equal(SalesFixtures.Now, dto.ConfirmedAt);
        Assert.Single(dto.Items!);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Confirm_IsRepeatable()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);

        var dto = await CreateConfirmHandler().Handle(new ConfirmSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Confirmed, dto.Status);
    }

    [Fact]
    public async Task Confirm_OfAnOrderOnHoldRequiresTheReleaseOfTheHold()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.OnHold);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateConfirmHandler().Handle(new ConfirmSalesOrderCommand(order.Id), CancellationToken.None));

        Assert.Contains("credit hold", error.Errors["status"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Confirm_OfACancelledOrderIsRefused()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Cancelled);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateConfirmHandler().Handle(new ConfirmSalesOrderCommand(order.Id), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("status"));
    }

    [Fact]
    public async Task Confirm_OfAnUnknownOrderIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateConfirmHandler().Handle(new ConfirmSalesOrderCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Confirm_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateConfirmHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Cancel_CancelsTheOrderAndKeepsTheReason()
    {
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);

        var dto = await CreateCancelHandler().Handle(new CancelSalesOrderCommand(order.Id, "customer left"), CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Cancelled, dto.Status);
        Assert.Equal("Cancellation reason: customer left", dto.Notes);
        Assert.Equal(SalesOrder.InventoryReleased, dto.InventoryStatus);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "cancelled", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(SalesOrderStatus.Shipped)]
    [InlineData(SalesOrderStatus.Completed)]
    [InlineData(SalesOrderStatus.Cancelled)]
    [InlineData(SalesOrderStatus.Rejected)]
    public async Task Cancel_OfAnOrderThatCannotBeCancelledIsRefused(string status)
    {
        var order = _sales.AddOrder(status: status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateCancelHandler().Handle(new CancelSalesOrderCommand(order.Id, "late"), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("status"));
    }

    [Fact]
    public async Task Cancel_OfAnUnknownOrderIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateCancelHandler().Handle(new CancelSalesOrderCommand(Guid.NewGuid(), "x"), CancellationToken.None));

    [Fact]
    public async Task Cancel_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateCancelHandler().Handle(null!, CancellationToken.None));

    private static Optional<T> Set<T>(T value) => new(value);

    private SaveSalesOrderCommand ValidCreate(string? status)
    {
        var contact = _sales.AddContact("Acme");
        return new SaveSalesOrderCommand
        {
            ContactId = Set<Guid?>(contact.Id),
            Date = Set<DateOnly?>(new DateOnly(2026, 3, 1)),
            Currency = Set<string?>("EUR"),
            Status = status is null ? default : Set<string?>(status),
            Items = Set<IReadOnlyList<SalesOrderLineInput>?>([SalesOrderHarness.Line()]),
        };
    }

    private DeleteSalesOrderCommandHandler CreateDeleteHandler() => new(_sales.Orders, _sales.Lines, _sales.UnitOfWork.Object);

    private ConfirmSalesOrderCommandHandler CreateConfirmHandler() => new(_sales.Orders, _pricing.Documents, _pricing.Guardrail, _sales.Transitions, _sales.Assembler, _sales.UnitOfWork.Object);

    private CancelSalesOrderCommandHandler CreateCancelHandler() => new(_sales.Orders, _sales.Transitions, _sales.Assembler, _sales.UnitOfWork.Object);
}
