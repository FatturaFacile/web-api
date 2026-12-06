// <copyright file="GetSalesKpisQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Kpis;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Kpis;

public sealed class GetSalesKpisQueryHandlerTests
{
    private static readonly DateOnly From = new(2026, 6, 1);
    private static readonly DateOnly To = new(2026, 6, 30);
    private readonly SalesOrderHarness _orders = new();
    private readonly InMemoryRepository<Quote> _quotes = new();
    private readonly InMemoryRepository<SalesReturn> _returns = new();

    [Fact]
    public async Task Handle_RequiresAQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutDataReportsZerosAndNoRates()
    {
        var kpis = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Equal((From, To), (kpis.Period.From, kpis.Period.To));
        Assert.Equal((0, 0, 0m), (kpis.OrderBacklog.OpenOrders, kpis.OrderBacklog.OpenLines, kpis.OrderBacklog.OpenNetValue));
        Assert.Null(kpis.FillRate.LineFillRate);
        Assert.Null(kpis.FillRate.QuantityFillRate);
        Assert.Null(kpis.QuoteConversion.ConversionRate);
        Assert.Null(kpis.QuoteConversion.OrderConversionRate);
        Assert.Equal((0, 0), (kpis.Returns.Opened, kpis.Returns.Credited));
    }

    [Fact]
    public async Task Handle_ValuesWhatTheOpenOrdersStillHaveToDeliver()
    {
        var open = _orders.AddOrder("SO-1", SalesOrderStatus.InFulfillment, date: From.AddMonths(-3));
        _orders.AddItem(open, quantity: 4m, unitPrice: 100m, delivered: 1m);
        _orders.AddItem(open, quantity: 2m, unitPrice: 10m, delivered: 2m);
        var closed = _orders.AddOrder("SO-2", SalesOrderStatus.Completed);
        _orders.AddItem(closed, quantity: 5m);

        var kpis = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Equal((1, 1, 300m), (kpis.OrderBacklog.OpenOrders, kpis.OrderBacklog.OpenLines, kpis.OrderBacklog.OpenNetValue));
    }

    [Fact]
    public async Task Handle_ComputesTheFillRateOfTheOrdersInThePeriod()
    {
        var shipped = _orders.AddOrder("SO-1", SalesOrderStatus.Shipped, date: From.AddDays(2));
        _orders.AddItem(shipped, quantity: 4m, delivered: 4m);
        _orders.AddItem(shipped, quantity: 6m, delivered: 2m);
        _orders.AddOrder("SO-DRAFT", SalesOrderStatus.Draft, date: From.AddDays(2));
        _orders.AddOrder("SO-OLD", SalesOrderStatus.Shipped, date: From.AddDays(-5));

        var fill = (await Handler().Handle(Query(), CancellationToken.None)).FillRate;

        Assert.Equal((1, 2, 1, 50m), (fill.Orders, fill.Lines, fill.LinesFullyDelivered, fill.LineFillRate));
        Assert.Equal((10m, 6m, 60m), (fill.QuantityOrdered, fill.QuantityDelivered, fill.QuantityFillRate));
    }

    [Fact]
    public async Task Handle_ComputesTheQuoteConversion()
    {
        var accepted = AddQuote("Q1", QuoteStatus.Accepted, 100m);
        AddQuote("Q2", QuoteStatus.Rejected, 50m);
        AddQuote("Q3", QuoteStatus.Expired, 25m);
        AddQuote("Q4", QuoteStatus.Sent, 10m);
        AddQuote("Q5", QuoteStatus.Superseded, 999m);
        AddQuote("Q6", QuoteStatus.Accepted, 1m, date: From.AddMonths(-2));
        var order = _orders.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        order.LinkQuote(accepted.Id);
        _orders.AddOrder("SO-2", SalesOrderStatus.Confirmed).LinkQuote(accepted.Id);
        var handler = Handler();

        var quotes = (await handler.Handle(Query(), CancellationToken.None)).QuoteConversion;

        Assert.Equal((4, 1, 1, 1, 1, 1), (quotes.Quotes, quotes.Accepted, quotes.Rejected, quotes.Expired, quotes.Open, quotes.ConvertedToOrder));
        Assert.Equal((185m, 100m, 33.33m, 25m), (quotes.QuotedNetValue, quotes.AcceptedNetValue, quotes.ConversionRate, quotes.OrderConversionRate));
    }

    [Fact]
    public void ConvertedQuoteStatus_IsTheStatusCountedAsAccepted() =>
        Assert.Equal("converted", GetSalesKpisQueryHandler.ConvertedQuoteStatus);

    [Fact]
    public async Task Handle_CountsTheOpenedAndCreditedReturns()
    {
        _returns.Items.Add(Return(From.AddDays(1), credited: true));
        _returns.Items.Add(Return(From.AddDays(2), credited: false));
        _returns.Items.Add(Return(From.AddDays(-9), credited: true));

        var returns = (await Handler().Handle(Query(), CancellationToken.None)).Returns;

        Assert.Equal((2, 1), (returns.Opened, returns.Credited));
    }

    private static GetSalesKpisQuery Query() => new() { From = new Optional<DateOnly?>(From), To = new Optional<DateOnly?>(To) };

    private static SalesReturn Return(DateOnly date, bool credited)
    {
        var salesReturn = new SalesReturn(Guid.NewGuid(), "RMA", date, "Broken");
        if (credited)
        {
            salesReturn.Approve(SalesFixtures.Now, by: null);
            salesReturn.Receive(SalesFixtures.Now, warehouseId: null);
            salesReturn.Credit(SalesFixtures.Now, Guid.NewGuid(), Guid.NewGuid());
        }

        return salesReturn;
    }

    private Quote AddQuote(string number, string status, decimal net, DateOnly? date = null)
    {
        var quote = SalesFixtures.Quote(number, status, date ?? From.AddDays(3), tenant: _orders.TenantId);
        quote.SetTotals(net, 0m, net, 0m, net);
        _quotes.Items.Add(quote);
        return quote;
    }

    private GetSalesKpisQueryHandler Handler() => new(_orders.Orders, _orders.Items, _quotes, _returns);
}
