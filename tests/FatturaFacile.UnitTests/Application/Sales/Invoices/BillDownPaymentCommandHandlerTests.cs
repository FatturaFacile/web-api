// <copyright file="BillDownPaymentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillDownPaymentCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Bill_ByPercentageIssuesADownPaymentInvoice()
    {
        var order = OrderWithValue();

        var dto = await Handler().Handle(new BillDownPaymentCommand(order.Id) { Percentage = new Optional<decimal?>(20m) }, CancellationToken.None);

        Assert.Equal((true, 20m, order.Id), (dto.IsDeposit, dto.TotalNet, dto.SalesOrderId));
    }

    [Fact]
    public async Task Bill_ByAmountIssuesADownPaymentInvoiceOfThatNet()
    {
        var order = OrderWithValue();

        var dto = await Handler().Handle(new BillDownPaymentCommand(order.Id) { Amount = new Optional<decimal?>(35.5m) }, CancellationToken.None);

        Assert.Equal((true, 35.5m), (dto.IsDeposit, dto.TotalNet));
    }

    [Fact]
    public async Task Bill_AppliesTheOverrides()
    {
        var order = OrderWithValue();
        var command = new BillDownPaymentCommand(order.Id)
        {
            Percentage = new Optional<decimal?>(10m),
            Overrides = new BillingOverrides { Notes = new Optional<string?>("Advance"), BankName = new Optional<string?>("Bank") },
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.Equal(("Advance", "Bank"), (dto.Notes, dto.BankName));
    }

    [Fact]
    public async Task Bill_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private SalesOrder OrderWithValue()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = _invoices.Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m);
        return order;
    }

    private BillDownPaymentCommandHandler Handler() => new(_invoices.OrderInvoicer);
}
