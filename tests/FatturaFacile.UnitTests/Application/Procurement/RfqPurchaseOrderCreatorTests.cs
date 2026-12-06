// <copyright file="RfqPurchaseOrderCreatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqPurchaseOrderCreatorTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    private readonly ProcurementHarness _harness = new();
    private Supplier _supplier = null!;
    private Rfq _rfq = null!;
    private RfqLine _first = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task CreateAsync_BuildsTheDraftOrderFromTheBid()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));
        var item = Item(bid, _first);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [item], null, null, CancellationToken.None);

        Assert.Equal((_supplier.Id, _rfq.Id, PurchaseOrderStatus.Draft), (order.SupplierId, order.RfqId, order.Status));
        Assert.Equal((Today, Today.AddDays(5)), (order.Date, order.ExpectedDeliveryDate));
        Assert.Equal(("EUR", 1m, "NET30", null), (order.Currency, order.ExchangeRate, order.PaymentTermsCode, order.Incoterms));
        Assert.Equal("Awarded from " + _rfq.RfqNumber, order.Notes);
        var line = Assert.Single(OrderLines(order));
        Assert.Equal(("Laptop", 5m, 90m, 22m, "PCS"), (line.Description, line.QuantityOrdered, line.UnitPrice, line.TaxRate, line.Uom));
        Assert.Equal((_first.Id, item.BidLine.Id), (line.RfqLineId, line.SupplierBidLineId));
        Assert.Null(line.SupplierCatalogId);
        Assert.Same(order, _harness.Repository<PurchaseOrder>().Items.Single());
    }

    [Fact]
    public async Task CreateAsync_TakesTheDeliveryDayAndTheNotesOfTheBuyer()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));
        var delivery = new DateOnly(2027, 3, 1);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], delivery, "Handle with care", CancellationToken.None);

        Assert.Equal(delivery, order.ExpectedDeliveryDate);
        Assert.Equal("Handle with care", order.Notes);
        Assert.Equal(delivery, Assert.Single(OrderLines(order)).ExpectedDeliveryDate);
    }

    [Fact]
    public async Task CreateAsync_FallsBackToTheDeliveryDayOfTheRfq()
    {
        await SeedAsync();
        var delivery = new DateOnly(2027, 4, 1);
        Revise(_rfq, delivery, "DAP");
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], null, "  ", CancellationToken.None);

        Assert.Equal(delivery, order.ExpectedDeliveryDate);
        Assert.Equal("DAP", order.Incoterms);
        Assert.Equal("Awarded from " + _rfq.RfqNumber, order.Notes);
    }

    [Fact]
    public async Task CreateAsync_WaitsForTheLongestLeadTimeOfTheAwardedLines()
    {
        await SeedAsync();
        var second = _harness.AddRfqLine(_rfq);
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 3), new RfqQuote(second, 20m, 9));

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first), Item(bid, second)], null, null, CancellationToken.None);

        Assert.Equal(Today.AddDays(9), order.ExpectedDeliveryDate);
        var lines = OrderLines(order);
        Assert.Equal(["Laptop", "Mouse"], lines.Select(l => l.Description));
        Assert.Equal([_first.Id, second.Id], lines.Select(l => l.RfqLineId));
    }

    [Fact]
    public async Task CreateAsync_DeliversTomorrowWhenNoLeadTimeIsKnown()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m));

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], null, null, CancellationToken.None);

        Assert.Equal(Today.AddDays(1), order.ExpectedDeliveryDate);
    }

    [Fact]
    public async Task CreateAsync_UsesTheLeadTimeOfTheBidForALineWithoutOne()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m));
        ReviseTerms(bid, "EUR", 1m, 30, null, lead: 12);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], null, null, CancellationToken.None);

        Assert.Equal(Today.AddDays(12), order.ExpectedDeliveryDate);
    }

    [Fact]
    public async Task CreateAsync_TakesTheTermsOfTheBid()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));
        ReviseTerms(bid, "CHF", 1.0821m, 60, "FOB", lead: 5);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], null, null, CancellationToken.None);

        Assert.Equal(("CHF", 1.0821m, "NET60", "FOB"), (order.Currency, order.ExchangeRate, order.PaymentTermsCode, order.Incoterms));
    }

    [Fact]
    public async Task CreateAsync_FallsBackToTheCurrencyOfTheRfqAndNoPaymentTermsOrRate()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));
        ReviseTerms(bid, " ", 0m, 0, null, lead: 5);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], null, null, CancellationToken.None);

        Assert.Equal(("EUR", 1m, null), (order.Currency, order.ExchangeRate, order.PaymentTermsCode));
    }

    [Fact]
    public async Task CreateAsync_PricesALineWithoutNetPriceOrTaxFromTheListedValues()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 80m, 5));
        var bidLine = _harness.Repository<RfqBidLine>().Items.Single();
        bidLine.SetPricing(0m, 400m, 0m, 5, null, null);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], null, null, CancellationToken.None);

        var line = Assert.Single(OrderLines(order));
        Assert.Equal((80m, 22m), (line.UnitPrice, line.TaxRate));
    }

    [Fact]
    public async Task CreateAsync_KeepsTheTaxRateOfTheBid()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 80m, 5));
        _harness.Repository<RfqBidLine>().Items.Single().SetPricing(80m, 400m, 4m, 5, null, null);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first)], null, null, CancellationToken.None);

        Assert.Equal(4m, Assert.Single(OrderLines(order)).TaxRate);
    }

    [Fact]
    public async Task CreateAsync_LinksTheCatalogEntryOfTheSkuOfTheLine()
    {
        await SeedAsync();
        var catalog = _harness.AddCatalog(_supplier.Id, "PN-9", "Laptop 16", c => c.SetInternalSku("SKU-9"));
        _first.SetDetails(new RfqLineDetails(null, null, null, "SKU-9", null, "PCS", null, null));
        var second = _harness.AddRfqLine(_rfq);
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5), new RfqQuote(second, 20m, 5));

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first), Item(bid, second)], null, null, CancellationToken.None);

        var lines = OrderLines(order);
        Assert.Equal(catalog.Id, lines[0].SupplierCatalogId);
        Assert.Null(lines[1].SupplierCatalogId);
    }

    [Fact]
    public async Task CreateAsync_DatesEachLineByPromiseThenByRequestThenByTheBuyerDay()
    {
        await SeedAsync();
        var promised = new DateOnly(2027, 1, 10);
        var requested = new DateOnly(2027, 1, 20);
        var buyer = new DateOnly(2027, 1, 30);
        _first.SetDetails(new RfqLineDetails(null, null, null, null, null, "PCS", null, requested));
        var second = _harness.AddRfqLine(_rfq);
        second.SetDetails(new RfqLineDetails(null, null, null, null, null, "PCS", null, requested));
        var third = _harness.AddRfqLine(_rfq, "Cable");
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5), new RfqQuote(second, 20m, 5), new RfqQuote(third, 5m, 5));
        _harness.Repository<RfqBidLine>().Items.Single(l => l.RfqLineId == _first.Id).SetPricing(90m, 450m, 22m, 5, promised, null);

        var order = await Creator().CreateAsync(_rfq, _supplier.Id, [Item(bid, _first), Item(bid, second), Item(bid, third)], buyer, null, CancellationToken.None);

        Assert.Equal([promised, requested, buyer], OrderLines(order).Select(l => l.ExpectedDeliveryDate));
    }

    [Fact]
    public async Task CreateAsync_RejectsMissingArguments()
    {
        await SeedAsync();
        var bid = _harness.AddBid(_rfq, _supplier, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));
        var creator = Creator();

        await Assert.ThrowsAsync<ArgumentNullException>(() => creator.CreateAsync(null!, _supplier.Id, [Item(bid, _first)], null, null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => creator.CreateAsync(_rfq, _supplier.Id, null!, null, null, CancellationToken.None));
    }

    private static void Revise(Rfq rfq, DateOnly delivery, string incoterms) =>
        rfq.Revise(new RfqHeader(rfq.Title, rfq.Description, rfq.Currency, incoterms, rfq.EffectiveDeadline(), delivery, rfq.Weights(), rfq.SealedBidding, rfq.CostCenterId, rfq.Notes));

    private static void ReviseTerms(RfqBid bid, string currency, decimal rate, int payment, string? incoterms, int? lead) =>
        bid.Revise(new RfqBidHeader(bid.QuoteReference, bid.QuoteDate, bid.ValidUntil, currency, rate, payment, incoterms, 0m, 0m, 0m, 0m, lead, bid.Status, null, null, null, bid.SubmittedAt));

    private RfqPurchaseOrderCreator Creator() => _harness.Service<RfqPurchaseOrderCreator>();

    private AwardedItem Item(RfqBid bid, RfqLine line) =>
        new(line, bid, _harness.Repository<RfqBidLine>().Items.Single(l => l.SupplierQuoteId == bid.Id && l.RfqLineId == line.Id));

    private List<PurchaseOrderLine> OrderLines(PurchaseOrder order) =>
        [.. _harness.Repository<PurchaseOrderLine>().Items.Where(l => l.PurchaseOrderId == order.Id).OrderBy(l => l.LineNumber)];

    private async Task SeedAsync()
    {
        _supplier = _harness.AddOrderableSupplier();
        _rfq = await _harness.PublishRfqAsync(_supplier);
        _first = _harness.Repository<RfqLine>().Items.Single();
    }
}
