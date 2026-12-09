// <copyright file="ReceivablesCoreOrderCreditFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreOrderCreditFlowTests
{
    private readonly ReceivablesCoreScenario _scenario = new();

    private SalesOrderTransitions Transitions => _scenario.Sales.Transitions;

    [Fact]
    public async Task Confirm_ApprovesAnOrderWithinTheLimit()
    {
        _ = _scenario.AddLimit(1000m);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        await Transitions.ConfirmAsync(order, CancellationToken.None);

        Assert.Equal((SalesOrderStatus.Confirmed, CreditStatuses.OrderApproved, null), (order.Status, order.CreditStatus, order.CreditHoldReason));
        Assert.Equal(SalesFixtures.Now, order.ConfirmedAt);
        VerifyEvent(order, "confirmed", Times.Once());
        Assert.Empty(_scenario.Harness.HoldRepository.Items);
    }

    [Fact]
    public async Task Confirm_PutsAnOrderOverTheLimitOnHoldWithAnActiveHold()
    {
        _ = _scenario.AddLimit(100m);
        _ = _scenario.AddInvoice("INV-1", gross: 122m);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        await Transitions.ConfirmAsync(order, CancellationToken.None);

        Assert.Equal((SalesOrderStatus.OnHold, CreditStatuses.OrderOnHold), (order.Status, order.CreditStatus));
        Assert.Equal("The exposure 244.00 exceeds the credit limit 100.00.", order.CreditHoldReason);
        var hold = Assert.Single(_scenario.Harness.HoldRepository.Items);
        Assert.Equal((order.Id, CreditStatuses.HoldTypeCreditLimit, true, _scenario.Harness.UserId, order.CreditHoldReason), (hold.SalesOrderId, hold.HoldType, hold.IsActive, hold.PlacedBy, hold.HoldReason));
        VerifyEvent(order, "credit_blocked", Times.Once());
        VerifyEvent(order, "confirmed", Times.Never());
        Assert.Null(order.ConfirmedAt);
    }

    [Fact]
    public async Task Confirm_InWarnModeConfirmsWithAWarning()
    {
        _scenario.SetSalesPreferences(/*lang=json,strict*/ """{ "credit_check_mode": "warn" }""");
        _ = _scenario.AddLimit(100m);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        await Transitions.ConfirmAsync(order, CancellationToken.None);

        Assert.Equal((SalesOrderStatus.Confirmed, CreditStatuses.OrderWarning), (order.Status, order.CreditStatus));
        Assert.Equal("The exposure 122.00 exceeds the credit limit 100.00.", order.CreditHoldReason);
        Assert.Empty(_scenario.Harness.HoldRepository.Items);
        VerifyEvent(order, "confirmed", Times.Once());
    }

    [Fact]
    public async Task Confirm_WithTheCheckSwitchedOffIsNotChecked()
    {
        _scenario.SetSalesPreferences(/*lang=json,strict*/ """{ "credit_check_mode": "off" }""");
        _ = _scenario.AddLimit(1m);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        await Transitions.ConfirmAsync(order, CancellationToken.None);

        Assert.Equal((SalesOrderStatus.Confirmed, SalesOrder.CreditNotChecked), (order.Status, order.CreditStatus));
    }

    [Fact]
    public async Task Confirm_RefusesAnOrderThatIsOnHoldAndANullOrder()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.OnHold, 100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Transitions.ConfirmAsync(order, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("status"));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Transitions.ConfirmAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Assemble_ListsTheActiveHoldsOldestFirstAndTheFirstAsTheCreditHold()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.OnHold, 100m);
        var later = AddHold(order, "Later", SalesFixtures.Now);
        var earlier = AddHold(order, "Earlier", SalesFixtures.Now.AddHours(-2));
        var released = AddHold(order, "Released", SalesFixtures.Now.AddHours(-3));
        released.Release(SalesFixtures.Now, null, null);
        _ = AddHold(_scenario.AddOrder(SalesOrderStatus.OnHold, 50m, "SO-OTHER"), "Other order", SalesFixtures.Now);

        var dto = await _scenario.Sales.Assembler.AssembleAsync(order, CancellationToken.None);

        Assert.Equal(earlier.Id, dto.CreditHoldId);
        Assert.Equal([earlier.Id.ToString(), later.Id.ToString()], dto.Holds.Select(h => h.Id));
        Assert.Equal(("active", "Earlier"), (dto.Holds[0].Status, dto.Holds[0].Reason));
        Assert.Equal(_scenario.Customer, dto.Contact!.Id);
    }

    [Fact]
    public async Task Assemble_WithoutHoldsLeavesTheCreditHoldEmpty()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Confirmed, 100m);

        var dto = await _scenario.Sales.Assembler.AssembleAsync(order, CancellationToken.None);
        var plain = _scenario.Sales.Assembler.Assemble(order, [], contact: null);

        Assert.Equal((null, 0), (dto.CreditHoldId, dto.Holds.Count));
        Assert.Equal((null, 0, null), (plain.CreditHoldId, plain.Holds.Count, plain.Contact));
        _ = Assert.Throws<ArgumentNullException>(() => _scenario.Sales.Assembler.Assemble(order, [], contact: null, null!));
    }

    private SalesOrderHold AddHold(SalesOrder order, string reason, DateTime placedAt)
    {
        var hold = new SalesOrderHold(order.Id, CreditStatuses.HoldTypeCreditLimit, reason, placedAt);
        hold.AssignTenant(order.TenantId);
        _scenario.Harness.HoldRepository.Items.Add(hold);
        return hold;
    }

    private void VerifyEvent(SalesOrder order, string name, Times times) =>
        _scenario.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, name, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            times);
}
