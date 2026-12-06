// <copyright file="BlanketAgreementBalanceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class BlanketAgreementBalanceTests
{
    private readonly BlanketAgreementHarness _harness = new();

    [Fact]
    public void IsExhausted_NullArguments_Throw()
    {
        var agreement = _harness.AddAgreement();

        Assert.Throws<ArgumentNullException>(() => BlanketAgreementBalance.IsExhausted(null!, []));
        Assert.Throws<ArgumentNullException>(() => BlanketAgreementBalance.IsExhausted(agreement, null!));
    }

    [Fact]
    public void IsExhausted_QuantityBased_NeedsEveryLineToBeFullyCalledOff()
    {
        var agreement = _harness.AddAgreement();
        var full = _harness.AddLine(agreement, "Full", 1, 10m, calledOff: 10m);
        var over = _harness.AddLine(agreement, "Over", 2, 10m, calledOff: 12m);
        var partial = _harness.AddLine(agreement, "Partial", 3, 10m, calledOff: 9m);

        Assert.False(BlanketAgreementBalance.IsExhausted(agreement, []));
        Assert.True(BlanketAgreementBalance.IsExhausted(agreement, [full, over]));
        Assert.False(BlanketAgreementBalance.IsExhausted(agreement, [full, over, partial]));
    }

    [Fact]
    public void IsExhausted_ValueBased_ComparesTheCalledOffAmountWithTheCommitment()
    {
        var empty = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, committed: 0m);
        var partial = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, committed: 100m);
        partial.AddCalledOff(99.9999m);
        var reached = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, committed: 100m);
        reached.AddCalledOff(100m);
        var over = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, committed: 100m);
        over.AddCalledOff(110m);

        Assert.False(BlanketAgreementBalance.IsExhausted(empty, []));
        Assert.False(BlanketAgreementBalance.IsExhausted(partial, []));
        Assert.True(BlanketAgreementBalance.IsExhausted(reached, []));
        Assert.True(BlanketAgreementBalance.IsExhausted(over, []));
    }

    [Fact]
    public Task RestoreAsync_NullOrder_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Sales.BlanketBalance.RestoreAsync(null!, CancellationToken.None));

    [Fact]
    public async Task RestoreAsync_GivesTheOpenQuantityBackAndReactivatesAnExhaustedAgreement()
    {
        var (agreement, line) = Exhausted();
        var order = _harness.AddCallOffOrder(agreement, (line, 4m, 1m));

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        Assert.Equal((7m, 70m), (line.CalledOffQuantity, line.CalledOffAmount));
        Assert.Equal((70m, "active"), (agreement.TotalCalledOffAmount, agreement.Status));
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "call_off_balance_restored", It.Is<IReadOnlyDictionary<string, object?>?>(p => MatchesRestore(p, line.Id, agreement.Id)), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RestoreAsync_RestoresEveryLineOfTheOrder()
    {
        var agreement = _harness.AddAgreement(status: "active", committed: 300m);
        var first = _harness.AddLine(agreement, "First", 1, 10m, 10m, calledOff: 10m);
        var second = _harness.AddLine(agreement, "Second", 2, 20m, 5m, calledOff: 20m);
        agreement.AddCalledOff(200m);
        var order = _harness.AddCallOffOrder(agreement, (first, 10m, 0m), (second, 20m, 5m));

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        Assert.Equal((0m, 0m), (first.CalledOffQuantity, first.CalledOffAmount));
        Assert.Equal((5m, 25m), (second.CalledOffQuantity, second.CalledOffAmount));
        Assert.Equal(25m, agreement.TotalCalledOffAmount);
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "call_off_balance_restored", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task RestoreAsync_ReactivatesAValueBasedAgreement()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, "active", committed: 100m);
        var line = _harness.AddLine(agreement, price: 10m, calledOff: 10m);
        agreement.AddCalledOff(100m);
        agreement.MarkExhausted();
        var order = _harness.AddCallOffOrder(agreement, (line, 3m, 0m));

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        Assert.Equal((70m, "active"), (agreement.TotalCalledOffAmount, agreement.Status));
    }

    [Fact]
    public async Task RestoreAsync_AFullyDeliveredLine_GivesNothingBack()
    {
        var (agreement, line) = Exhausted();
        var order = _harness.AddCallOffOrder(agreement, (line, 4m, 4m));

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        Assert.Equal((10m, 100m), (line.CalledOffQuantity, line.CalledOffAmount));
        Assert.Equal((100m, "exhausted"), (agreement.TotalCalledOffAmount, agreement.Status));
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(It.IsAny<string>(), It.IsAny<Guid>(), "call_off_balance_restored", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RestoreAsync_AnExhaustedAgreementThatStaysFullyCalledOff_StaysExhausted()
    {
        var agreement = _harness.AddAgreement(status: "active", committed: 150m);
        var line = _harness.AddLine(agreement, target: 10m, price: 10m, calledOff: 12m);
        agreement.AddCalledOff(120m);
        agreement.MarkExhausted();
        var order = _harness.AddCallOffOrder(agreement, (line, 1m, 0m));

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        Assert.Equal(11m, line.CalledOffQuantity);
        Assert.Equal("exhausted", agreement.Status);
    }

    [Fact]
    public async Task RestoreAsync_SkipsTheItemsWithoutAKnownAgreementLine()
    {
        var (agreement, line) = Exhausted();
        var other = _harness.AddAgreement(status: "active", number: "BA-2026-0002");
        var foreign = _harness.AddLine(other);
        var order = _harness.AddCallOffOrder(agreement, (foreign, 2m, 0m));
        _ = _harness.Sales.AddItem(order, "Plain line", 5, 3m);

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        Assert.Equal(10m, line.CalledOffQuantity);
        Assert.Equal((0m, 100m), (foreign.CalledOffQuantity, agreement.TotalCalledOffAmount));
        Assert.Equal("exhausted", agreement.Status);
    }

    [Fact]
    public async Task RestoreAsync_AnOrderThatIsNotACallOff_IsLeftUntouched()
    {
        var (agreement, line) = Exhausted();
        var order = _harness.Sales.AddOrder();
        _harness.Sales.AddItem(order).LinkBlanketLine(line.Id);

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        Assert.Equal((10m, 100m, "exhausted"), (line.CalledOffQuantity, agreement.TotalCalledOffAmount, agreement.Status));
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RestoreAsync_AMissingAgreement_IsIgnored()
    {
        var order = _harness.Sales.AddOrder();
        order.MarkCallOff(Guid.NewGuid(), warehouseId: null, requestedDeliveryDate: null);
        _harness.Sales.AddItem(order).LinkBlanketLine(Guid.NewGuid());

        await _harness.Sales.BlanketBalance.RestoreAsync(order, CancellationToken.None);

        _harness.Sales.Events.Verify(
            e => e.RecordAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Cancel_ACallOffOrder_GivesTheBalanceBack()
    {
        var (agreement, line) = Exhausted();
        var order = _harness.AddCallOffOrder(agreement, (line, 4m, 0m));

        await _harness.Sales.Transitions.CancelAsync(order, "Customer request", CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Cancelled, order.Status);
        Assert.Equal((6m, 60m), (line.CalledOffQuantity, line.CalledOffAmount));
        Assert.Equal((60m, "active"), (agreement.TotalCalledOffAmount, agreement.Status));
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "call_off_balance_restored", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "cancelled", It.Is<IReadOnlyDictionary<string, object?>?>(p => p != null && Equals(p["reason"], "Customer request")), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Cancel_AnOrdinaryOrder_DoesNotTouchAnyAgreement()
    {
        var (agreement, line) = Exhausted();
        var order = _harness.Sales.AddOrder();
        _harness.Sales.AddItem(order);

        await _harness.Sales.Transitions.CancelAsync(order, "Customer request", CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Cancelled, order.Status);
        Assert.Equal((10m, 100m, "exhausted"), (line.CalledOffQuantity, agreement.TotalCalledOffAmount, agreement.Status));
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "call_off_balance_restored", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "cancelled", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private static bool MatchesRestore(IReadOnlyDictionary<string, object?>? payload, Guid lineId, Guid agreementId)
    {
        if (payload is null)
        {
            return false;
        }

        var amounts = Equals(payload["quantity"], 3m) && Equals(payload["amount"], 30m);
        return amounts && Equals(payload["line_id"], lineId) && Equals(payload["blanket_agreement_id"], agreementId);
    }

    private (BlanketAgreement Agreement, BlanketAgreementLine Line) Exhausted()
    {
        var agreement = _harness.AddAgreement(status: "active", committed: 100m);
        var line = _harness.AddLine(agreement, target: 10m, price: 10m, calledOff: 10m);
        agreement.AddCalledOff(100m);
        agreement.MarkExhausted();
        return (agreement, line);
    }
}
