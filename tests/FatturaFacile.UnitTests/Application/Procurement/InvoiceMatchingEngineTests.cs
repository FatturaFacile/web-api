// <copyright file="InvoiceMatchingEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchingEngineTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchingEngineTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Evaluate_OfAnInvoiceThatFollowsTheOrderAndTheReceipt_IsMatched()
    {
        var result = Evaluate(received: 10m, invoicePrice: 5m, invoiceQuantity: 10m);

        Assert.Equal(InvoiceMatchTypes.ThreeWay, result.Type);
        Assert.Equal(InvoiceMatchStatuses.Matched, result.Status);
        Assert.All(result.Lines, line => Assert.False(line.IsBlocking));
        Assert.Empty(result.Reasons);
    }

    [Fact]
    public void Evaluate_WithAPriceAboveTheOrder_IsBlocked()
    {
        var result = Evaluate(received: 10m, invoicePrice: 9m, invoiceQuantity: 10m);

        Assert.Equal(InvoiceMatchStatuses.BlockedDiscrepancy, result.Status);
        Assert.Contains(result.Lines, line => string.Equals(line.Status, InvoiceMatchLineStatuses.PriceVariance, StringComparison.Ordinal));
        Assert.NotEmpty(result.Reasons);
    }

    [Fact]
    public void Evaluate_WithAPriceInsideTheTolerance_IsWithinTolerance()
    {
        var result = Evaluate(received: 10m, invoicePrice: 5.2m, invoiceQuantity: 10m, tolerance: new MatchTolerance(10m, 0m, 0m, 0m));

        Assert.Equal(InvoiceMatchStatuses.WithinTolerance, result.Status);
    }

    [Fact]
    public void Evaluate_ForMoreThanWasReceived_IsBlocked()
    {
        var result = Evaluate(received: 4m, invoicePrice: 5m, invoiceQuantity: 10m);

        Assert.Equal(InvoiceMatchStatuses.BlockedDiscrepancy, result.Status);
        Assert.Contains(result.Lines, line => line.IsBlocking);
    }

    [Fact]
    public void Evaluate_WithoutAnyReceipt_IsBlocked()
    {
        var result = Evaluate(received: 0m, invoicePrice: 5m, invoiceQuantity: 10m);

        Assert.True(InvoiceMatchStatuses.IsBlocking(result.Status));
    }

    [Fact]
    public void Evaluate_CountsWhatWasInvoicedBefore()
    {
        var result = Evaluate(received: 10m, invoicePrice: 5m, invoiceQuantity: 10m, previouslyInvoiced: 10m);

        Assert.True(InvoiceMatchStatuses.IsBlocking(result.Status));
    }

    [Fact]
    public void EvaluateWithoutOrder_ProducesAResultForTheInvoice()
    {
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, line) = _data.AddInvoice(supplier);

        var result = InvoiceMatchingEngine.EvaluateWithoutOrder(invoice, [line]);

        Assert.NotEmpty(result.Status);
        Assert.NotNull(result.Figures);
    }

    [Fact]
    public void Guards_RejectNulls()
    {
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchingEngine.Evaluate(null!));
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchingEngine.EvaluateWithoutOrder(null!, []));
    }

    private MatchResult Evaluate(decimal received, decimal invoicePrice, decimal invoiceQuantity, MatchTolerance? tolerance = null, decimal previouslyInvoiced = 0m)
    {
        var (supplier, order, orderLine) = _data.AddOrder(10m, 5m);
        var (invoice, line) = _data.AddInvoice(supplier, invoiceQuantity, invoicePrice);
        var book = new ToleranceBook([], tolerance ?? new MatchTolerance(0m, 0m, 0m, 0m), supplier);
        var evidence = new MatchEvidence(
            invoice,
            [line],
            order,
            [new MatchOrderLine(orderLine, null, null, null)],
            new Dictionary<Guid, decimal> { [orderLine.Id] = received },
            new Dictionary<Guid, decimal> { [orderLine.Id] = previouslyInvoiced },
            HeaderInvoiced: 0m,
            PriceFactor: null,
            book);
        return InvoiceMatchingEngine.Evaluate(evidence);
    }
}
