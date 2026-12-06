// <copyright file="BillSalesOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillSalesOrderCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Bill_WithoutLinesInvoicesWhatIsOpen()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = _invoices.Sales.AddItem(order, "A", 0, quantity: 3m, unitPrice: 10m);

        var dto = await Handler().Handle(new BillSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal((order.Id, 30m), (dto.SalesOrderId, dto.TotalNet));
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
    }

    [Fact]
    public async Task Bill_WithLinesInvoicesOnlyTheRequestedQuantities()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var line = _invoices.Sales.AddItem(order, "A", 0, quantity: 10m, unitPrice: 10m);
        var command = new BillSalesOrderCommand(order.Id)
        {
            Lines = new Optional<IReadOnlyList<RequestedOrderLine>?>([new RequestedOrderLine(line.Id, 4m)]),
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.Equal(40m, dto.TotalNet);
        Assert.Equal(4m, line.QuantityInvoiced);
        Assert.Equal(SalesOrder.BillingPartiallyBilled, order.BillingStatus);
    }

    [Fact]
    public async Task Bill_AppliesTheOverridesOfTheCommand()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = _invoices.Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 10m);
        var command = new BillSalesOrderCommand(order.Id)
        {
            Overrides = new BillingOverrides { Notes = new Optional<string?>("Please pay soon"), DueDate = new Optional<DateOnly?>(new DateOnly(2026, 9, 1)) },
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.Equal(("Please pay soon", new DateOnly(2026, 9, 1)), (dto.Notes, dto.DueDate));
    }

    [Fact]
    public async Task Bill_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private BillSalesOrderCommandHandler Handler() => new(_invoices.OrderInvoicer);
}
