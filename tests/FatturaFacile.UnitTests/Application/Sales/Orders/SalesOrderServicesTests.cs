// <copyright file="SalesOrderServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Orders;

public sealed class SalesOrderServicesTests
{
    private readonly SalesOrderHarness _sales = new();

    [Fact]
    public async Task LineStore_ListsTheLinesOfTheOrderInTheOrderTheyWereWritten()
    {
        var order = _sales.AddOrder();
        var other = _sales.AddOrder("SO-2026-0002");
        _ = _sales.AddItem(order, "B", position: 1);
        _ = _sales.AddItem(order, "A", position: 0);
        _ = _sales.AddItem(other, "Other");

        var lines = await _sales.Lines.ListAsync(order.Id, CancellationToken.None);

        Assert.Equal(["A", "B"], lines.Select(l => l.Description));
    }

    [Fact]
    public async Task LineStore_WritesTheLinesTheTenantAndTheTotals()
    {
        var order = _sales.AddOrder();
        var product = Guid.NewGuid();
        SalesOrderLineInput[] inputs =
        [
            new(product, "A", 2m, 50m, 22m, null, 3m, "KG", "fragile"),
            new(null, "B", 1m, 100m, 10m, 10m),
        ];

        var totals = await _sales.Lines.WriteAsync(order, inputs, replace: false, CancellationToken.None);

        Assert.Equal((200m, 10m, 190m, 31m, 221m), (totals.Subtotal, totals.DiscountTotal, totals.TotalNet, totals.TotalTax, totals.TotalGross));
        Assert.Equal((190m, 221m), (order.TotalNet, order.TotalGross));
        var first = _sales.Items.Added[0];
        Assert.Equal((order.Id, _sales.TenantId, product, 0, 100m), (first.SalesOrderId, first.TenantId, first.ProductId, first.Position, first.LineTotal));
        Assert.Equal((3m, "KG", "fragile"), (first.CostPrice, first.Uom, first.Notes));
        Assert.Equal((1, 90m, 10m), (_sales.Items.Added[1].Position, _sales.Items.Added[1].LineTotal, _sales.Items.Added[1].DiscountPercentage));
    }

    [Fact]
    public async Task LineStore_ReplacingRemovesTheStoredLinesOfThatOrderOnly()
    {
        var order = _sales.AddOrder();
        var other = _sales.AddOrder("SO-2026-0002");
        _ = _sales.AddItem(order, "Old");
        _ = _sales.AddItem(other, "Other");

        _ = await _sales.Lines.WriteAsync(order, [SalesOrderHarness.Line(description: "New")], replace: true, CancellationToken.None);

        Assert.Equal(["Other", "New"], _sales.Items.Items.Select(i => i.Description));
    }

    [Fact]
    public async Task LineStore_UsesTheTenantProviderWhenTheOrderHasNoTenant()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-1", SalesFixtures.Today, "EUR");

        _ = await _sales.Lines.WriteAsync(order, [SalesOrderHarness.Line()], replace: false, CancellationToken.None);

        Assert.Equal(_sales.TenantId, _sales.Items.Added.Single().TenantId);
    }

    [Fact]
    public async Task LineStore_RejectsNullArguments()
    {
        var order = _sales.AddOrder();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Lines.WriteAsync(null!, [], replace: false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Lines.WriteAsync(order, null!, replace: false, CancellationToken.None));
    }

    [Fact]
    public async Task Registrar_NumbersTheOrderOnTheSeriesOfTheDocumentYear()
    {
        var contact = Guid.NewGuid();

        var order = await _sales.Registrar.RegisterAsync(
            contact,
            new DateOnly(2027, 1, 5),
            "EUR",
            created => created.SetNotes("configured"),
            [SalesOrderHarness.Line()],
            CancellationToken.None);

        Assert.Equal("SO-2027-0001", order.OrderNumber);
        Assert.Equal("configured", order.Notes);
        Assert.Same(order, Assert.Single(_sales.Orders.Added));
        Assert.Single(_sales.Items.Added);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "created", null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Registrar_RejectsNullArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Registrar.RegisterAsync(Guid.NewGuid(), SalesFixtures.Today, null!, _ => { }, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Registrar.RegisterAsync(Guid.NewGuid(), SalesFixtures.Today, "EUR", null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Registrar.RegisterAsync(Guid.NewGuid(), SalesFixtures.Today, "EUR", _ => { }, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Transitions_RejectNullArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Transitions.ConfirmAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Transitions.CancelAsync(null!, "x", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _sales.Transitions.CancelAsync(_sales.AddOrder(), " ", CancellationToken.None));
    }

    [Fact]
    public async Task Assembler_RejectsNullArguments()
    {
        var order = _sales.AddOrder();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Assembler.AssembleAsync(null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => _sales.Assembler.Assemble(null!, [], null));
        Assert.Throws<ArgumentNullException>(() => _sales.Assembler.Assemble(order, null!, null));
    }

    [Fact]
    public void Assembler_SummarizesAContactOrNothing()
    {
        var contact = _sales.AddContact("Acme");

        Assert.Equal(new SalesOrderContactDto(contact.Id, "Acme"), SalesOrderAssembler.Summarize(contact));
        Assert.Null(SalesOrderAssembler.Summarize(null));
    }

    [Fact]
    public void Rules_RejectNullArguments()
    {
        var order = _sales.AddOrder();

        Assert.Throws<ArgumentNullException>(() => SalesOrderLifecycleRules.AssertLinesReplaceable(null!, []));
        Assert.Throws<ArgumentNullException>(() => SalesOrderLifecycleRules.AssertLinesReplaceable(order, null!));
        Assert.Throws<ArgumentNullException>(() => SalesOrderLifecycleRules.AssertDeletable(null!));
        Assert.Throws<ArgumentNullException>(() => SalesOrderLifecycleRules.AssertConfirmable(null!));
        Assert.Throws<ArgumentNullException>(() => SalesOrderLifecycleRules.AssertCancellable(null!));
    }

    [Fact]
    public void Rules_AllowTheMovesOfTheStateMachine()
    {
        SalesOrderLifecycleRules.AssertTransition(SalesOrderStatus.Draft, SalesOrderStatus.Confirmed);
        SalesOrderLifecycleRules.AssertConfirmable(_sales.AddOrder());
        SalesOrderLifecycleRules.AssertCancellable(_sales.AddOrder(status: SalesOrderStatus.InFulfillment));
        SalesOrderLifecycleRules.AssertLinesReplaceable(_sales.AddOrder(), []);
        SalesOrderLifecycleRules.AssertDeletable([]);

        var error = Assert.Throws<RequestValidationException>(() => SalesOrderLifecycleRules.AssertTransition(SalesOrderStatus.Completed, SalesOrderStatus.Draft));
        Assert.Equal("A document in status completed cannot move to draft.", error.Errors["status"][0]);
    }

    [Fact]
    public async Task Converter_CreatesAConfirmedOrderFromTheQuote()
    {
        var quote = AddQuote();
        var items = new[]
        {
            AddQuoteItem(quote, "A", 0, quantity: 2m, unitPrice: 50m, taxRate: 22m, cost: 30m, uom: "KG"),
            AddQuoteItem(quote, "B", 1, quantity: 1m, unitPrice: 100m, taxRate: 10m, cost: 0m, uom: null),
        };

        var outcome = await _sales.Converter().ConvertAsync(quote, items, CancellationToken.None);

        var order = Assert.Single(_sales.Orders.Added);
        Assert.Equal(order.Id, outcome.DocumentId);
        Assert.Equal(("SO-2026-0001", SalesFixtures.Today, SalesFixtures.Today.AddDays(30), SalesOrderStatus.Confirmed), (order.OrderNumber, order.Date, order.DueDate, order.Status));
        Assert.Equal(("Converted from Quote QT-2026-0001", quote.Id, quote.ContactId, "EUR"), (order.Notes, order.QuoteId, order.ContactId, order.Currency));
        Assert.Equal((200m, 32m, 232m), (order.TotalNet, order.TotalTax, order.TotalGross));
        Assert.Equal(SalesFixtures.Now, order.ConfirmedAt);
        Assert.Equal(SalesOrderStatus.Confirmed, order.Status);
        Assert.Equal(["A", "B"], _sales.Items.Added.Select(i => i.Description));
        Assert.Equal((30m, "KG"), (_sales.Items.Added[0].CostPrice, _sales.Items.Added[0].Uom));
        Assert.Equal("EA", _sales.Items.Added[1].Uom);
        Assert.Equal((order.Id, QuoteStatus.Accepted), (quote.ConvertedToOrderId, quote.Status));
        Assert.Equal("SO-2026-0001", outcome.Document.GetProperty("order_number").GetString());
        Assert.Equal(2, outcome.Document.GetProperty("items").GetArrayLength());
        Assert.Equal("232.00", outcome.Document.GetProperty("total_gross").GetString());
        Assert.Equal(JsonValueKind.Array, outcome.Document.GetProperty("holds").ValueKind);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "converted_to_order", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "confirmed", null, It.IsAny<CancellationToken>()), Times.Once);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Converter_PlacesOrderOnCreditHoldAtomicallyWhenCreditCheckBlocks()
    {
        var quote = AddQuote();
        var validFrom = SalesFixtures.Today.AddDays(-1);
        var limit = new CreditLimit(quote.ContactId, "EUR", 50m, validFrom);
        limit.Apply(new CreditLimitTerms("EUR", 50m, 0m, InsurerName: null, PolicyNumber: null, 100m, null, 0m, CreditReactionPolicy.BlockOrder, validFrom, null, true, Notes: null));
        limit.AssignTenant(_sales.TenantId);
        limit.StampCreated(SalesFixtures.Now, by: null);
        _sales.Receivables.Limits.Items.Add(limit);
        var items = new[] { AddQuoteItem(quote, "A", 0, quantity: 1m, unitPrice: 100m, taxRate: 22m, cost: 0m, uom: null) };

        var outcome = await _sales.Converter().ConvertAsync(quote, items, CancellationToken.None);

        var order = Assert.Single(_sales.Orders.Added);
        Assert.Equal(order.Id, outcome.DocumentId);
        Assert.Equal(SalesOrderStatus.OnHold, order.Status);
        Assert.Single(_sales.Receivables.HoldRepository.Added);
        Assert.Equal(order.Id, quote.ConvertedToOrderId);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Converter_CopiesTheCommercialTermsOfTheQuote()
    {
        var quote = AddQuote();
        var priceList = Guid.NewGuid();
        var policy = Guid.NewGuid();
        quote.SetCommercialTerms(priceList, policy, "30 days", "courier");
        var items = new[] { AddQuoteItem(quote, "A", 0, quantity: 1m, unitPrice: 10m, taxRate: 0m, cost: 0m, uom: null) };

        _ = await _sales.Converter().ConvertAsync(quote, items, CancellationToken.None);

        var order = _sales.Orders.Added.Single();
        Assert.Equal((priceList, policy, "30 days", "courier"), (order.PriceListId, order.DiscountPolicyId, order.PaymentTerms, order.ShippingMethod));
    }

    [Fact]
    public async Task Converter_KeepsAnAcceptedQuoteAccepted()
    {
        var quote = AddQuote(QuoteStatus.Accepted);
        var items = new[] { AddQuoteItem(quote, "A", 0, quantity: 1m, unitPrice: 10m, taxRate: 0m, cost: 0m, uom: null) };

        _ = await _sales.Converter().ConvertAsync(quote, items, CancellationToken.None);

        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.NotNull(quote.ConvertedToOrderId);
    }

    [Fact]
    public async Task Converter_RefusesAQuoteThatWasAlreadyConverted()
    {
        var quote = AddQuote(QuoteStatus.Accepted);
        quote.MarkConvertedToOrder(Guid.NewGuid());
        var items = new[] { AddQuoteItem(quote, "A", 0, quantity: 1m, unitPrice: 10m, taxRate: 0m, cost: 0m, uom: null) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _sales.Converter().ConvertAsync(quote, items, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("quote"));
        Assert.Empty(_sales.Orders.Added);
    }

    [Fact]
    public async Task Converter_RefusesAQuoteThatAlreadyHasAnOrder()
    {
        var quote = AddQuote();
        var existing = _sales.AddOrder();
        existing.LinkQuote(quote.Id);
        var items = new[] { AddQuoteItem(quote, "A", 0, quantity: 1m, unitPrice: 10m, taxRate: 0m, cost: 0m, uom: null) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _sales.Converter().ConvertAsync(quote, items, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("quote"));
    }

    [Fact]
    public async Task Converter_RejectsNullArguments()
    {
        var quote = AddQuote();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Converter().ConvertAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Converter().ConvertAsync(quote, null!, CancellationToken.None));
    }

    [Fact]
    public void Json_SerializesTheOrderWithSnakeCaseNames()
    {
        var order = _sales.AddOrder();
        var dto = _sales.Assembler.Assemble(order, [], null);

        var json = SalesOrderJson.ToElement(dto);

        Assert.Equal(order.Id, json.GetProperty("id").GetGuid());
        Assert.Equal("0.00", json.GetProperty("total_net").GetString());
        Assert.False(json.TryGetProperty("contact", out _));
        Assert.Throws<ArgumentNullException>(() => SalesOrderJson.ToElement(null!));
    }

#pragma warning disable S107
    private static QuoteItem AddQuoteItem(Quote quote, string description, int position, decimal quantity, decimal unitPrice, decimal taxRate, decimal cost, string? uom)
    {
        var item = SalesFixtures.Item(quote, description, position, quantity, unitPrice, taxRate);
        item.SetCosts(cost, 0m);
        item.SetUom(uom);
        return item;
    }
#pragma warning restore S107

    private Quote AddQuote(string status = QuoteStatus.Draft) =>
        SalesFixtures.Quote(status: status, contact: Guid.NewGuid(), tenant: _sales.TenantId);
}
