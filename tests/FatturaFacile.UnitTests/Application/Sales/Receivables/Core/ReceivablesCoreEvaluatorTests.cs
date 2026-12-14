// <copyright file="ReceivablesCoreEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreEvaluatorTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivablesHarness Harness => _scenario.Harness;

    [Fact]
    public async Task Evaluate_AGoodCustomerHasNoHold()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(10));

        var profile = await Harness.Evaluator.EvaluateAsync(_scenario.Customer, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditStatuses.Good, CreditStatuses.RiskLow, false, 122m, 0m), (profile.CreditStatus, profile.RiskRating, profile.IsCreditHold, profile.UsedCredit, profile.OverdueAmount));
        Assert.Equal(SalesFixtures.Now, profile.LastEvaluatedAt);
    }

    [Fact]
    public async Task Evaluate_AnOverdueInvoiceIsAWarning()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-10));

        var profile = await Harness.Evaluator.EvaluateAsync(_scenario.Customer, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditStatuses.Warning, CreditStatuses.RiskMedium, false, 122m, 1, 10), (profile.CreditStatus, profile.RiskRating, profile.IsCreditHold, profile.OverdueAmount, profile.OverdueInvoicesCount, profile.MaxOverdueDays));
    }

    [Fact]
    public async Task Evaluate_AnInvoiceOlderThanTheThresholdBlocksTheCustomer()
    {
        _scenario.SetSalesPreferences(/*lang=json,strict*/ """{ "credit_block_overdue_days": 5 }""");
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-10));

        var profile = await Harness.Evaluator.EvaluateAsync(_scenario.Customer, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditStatuses.Blocked, CreditStatuses.RiskCritical, true), (profile.CreditStatus, profile.RiskRating, profile.IsCreditHold));
        Assert.Equal("The customer has invoices 10 days overdue, above the limit of 5 days.", profile.HoldReason);
    }

    [Fact]
    public async Task Evaluate_AnExposureAboveTheProfileLimitPutsTheCustomerOnHold()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(10));

        var profile = await Harness.Evaluator.UpdateCreditLimitAsync(_scenario.Customer, 100m, Harness.UserId, CancellationToken.None);

        Assert.Equal((CreditStatuses.Hold, CreditStatuses.RiskHigh, true, 100m, Harness.UserId), (profile.CreditStatus, profile.RiskRating, profile.IsCreditHold, profile.CreditLimit, profile.EvaluatedBy));
        Assert.Equal("The exposure 122.00 exceeds the credit limit 100.00.", profile.HoldReason);
    }

    [Fact]
    public async Task Evaluate_CommittedOrdersCountUnlessTheyAreExcluded()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Confirmed, 100m);

        var all = await Harness.Evaluator.EvaluateAsync(_scenario.Customer, excludeOrderId: null, CancellationToken.None);
        Assert.Equal((122m, 122m), (all.PendingOrdersAmount, all.TotalExposure));

        var without = await Harness.Evaluator.EvaluateAsync(_scenario.Customer, order.Id, CancellationToken.None);
        Assert.Equal((0m, 0m), (without.PendingOrdersAmount, without.TotalExposure));
    }

    [Fact]
    public async Task CheckOrder_ModeOffApprovesWithoutChecking()
    {
        _scenario.SetSalesPreferences(/*lang=json,strict*/ """{ "credit_check_mode": "off" }""");
        _ = _scenario.AddLimit(10m);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var check = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.Equal((true, SalesOrder.CreditNotChecked, null, 0m, 0m), (check.Approved, check.Status, check.Reason, check.Exposure, check.Limit));
        Assert.Empty(Harness.ProfileRepository.Items);
    }

    [Fact]
    public async Task CheckOrder_ApprovesAnOrderWithoutAnyLimit()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var check = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.Equal((true, CreditStatuses.OrderApproved, null, 122m, 0m), (check.Approved, check.Status, check.Reason, check.Exposure, check.Limit));
    }

    [Theory]
    [InlineData("block", false, "on_hold")]
    [InlineData("warn", true, "warning")]
    public async Task CheckOrder_TheProfileLimitHoldsOrWarnsAccordingToTheMode(string mode, bool approved, string status)
    {
        _scenario.SetSalesPreferences("{ \"credit_check_mode\": \"" + mode + "\" }");
        _ = await Harness.Evaluator.UpdateCreditLimitAsync(_scenario.Customer, 200m, userId: null, CancellationToken.None);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 200m);

        var check = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.Equal((approved, status, 244m, 200m), (check.Approved, check.Status, check.Exposure, check.Limit));
        Assert.Equal("The order of 244.00 brings the exposure to 244.00, above the credit limit 200.00.", check.Reason);
    }

    [Fact]
    public async Task CheckOrder_ACustomerAlreadyOverTheProfileLimitReportsTheHoldReason()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(10));
        _ = await Harness.Evaluator.UpdateCreditLimitAsync(_scenario.Customer, 100m, userId: null, CancellationToken.None);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var check = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.Equal((false, CreditStatuses.OrderOnHold, "The exposure 122.00 exceeds the credit limit 100.00.", 244m, 100m), (check.Approved, check.Status, check.Reason, check.Exposure, check.Limit));
    }

    [Fact]
    public async Task CheckOrder_AnOrderWithinTheProfileLimitIsApproved()
    {
        _ = await Harness.Evaluator.UpdateCreditLimitAsync(_scenario.Customer, 500m, userId: null, CancellationToken.None);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var check = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.Equal((true, CreditStatuses.OrderApproved, null, 122m, 500m), (check.Approved, check.Status, check.Reason, check.Exposure, check.Limit));
    }

    [Theory]
    [InlineData("block", false, "on_hold")]
    [InlineData("warn", true, "warning")]
    public async Task CheckOrder_ACreditLimitOfTheCatalogDecidesWhenThereIsOne(string mode, bool approved, string status)
    {
        _scenario.SetSalesPreferences("{ \"credit_check_mode\": \"" + mode + "\" }");
        _ = _scenario.AddLimit(100m);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var check = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.Equal((approved, status, 122m, 100m), (check.Approved, check.Status, check.Exposure, check.Limit));
        Assert.Equal("The exposure 122.00 exceeds the credit limit 100.00.", check.Reason);
    }

    [Fact]
    public async Task CheckOrder_ACatalogLimitThatOnlyBlocksDeliveryNotesWarns()
    {
        _ = _scenario.AddLimit(100m, CreditReactionPolicy.BlockDeliveryNote);
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var check = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.Equal((true, CreditStatuses.OrderWarning), (check.Approved, check.Status));
        Assert.NotNull(check.Reason);
    }

    [Fact]
    public async Task CheckOrder_ACatalogLimitWithRoomOrAnOverrideApproves()
    {
        _ = _scenario.AddLimit(100m);
        _ = _scenario.AddOverride("order");
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var overridden = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);
        Assert.Equal((true, CreditStatuses.OrderApproved, null), (overridden.Approved, overridden.Status, overridden.Reason));

        var other = new ReceivablesCoreScenario();
        _ = other.AddLimit(1000m);
        var roomy = await other.Harness.Evaluator.CheckOrderAsync(other.AddOrder(SalesOrderStatus.Draft, 100m), CancellationToken.None);
        Assert.Equal((true, CreditStatuses.OrderApproved, null), (roomy.Approved, roomy.Status, roomy.Reason));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Harness.Evaluator.CheckOrderAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Holds_PlacingAHoldKeepsTheOrderOnHold()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);
        var user = Guid.NewGuid();

        var hold = await Harness.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over limit", user, CancellationToken.None);

        Assert.Equal((SalesOrderStatus.OnHold, CreditStatuses.OrderOnHold, true, user, order.TenantId), (order.Status, order.CreditStatus, hold.IsActive, hold.PlacedBy, hold.TenantId));
        Assert.Same(hold, Assert.Single(Harness.HoldRepository.Added));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Harness.Holds.PlaceAsync(null!, CreditStatuses.HoldTypeCreditLimit, "x", userId: null, CancellationToken.None));
    }

    [Fact]
    public async Task Holds_ReleasingTheLastHoldConfirmsTheOrder()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);
        var hold = await Harness.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over limit", userId: null, CancellationToken.None);
        var user = Guid.NewGuid();

        var released = await Harness.Holds.ReleaseAsync(hold.Id, user, "Paid", CancellationToken.None);

        Assert.Equal((CreditStatuses.HoldReleased, user, "Paid"), (released.Status, released.ReleasedBy, released.ReleaseNotes));
        Assert.Equal((SalesOrderStatus.Confirmed, CreditStatuses.OrderApproved), (order.Status, order.CreditStatus));
    }

    [Fact]
    public async Task Holds_ReleasingOneOfTwoHoldsKeepsTheOrderOnHold()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);
        var first = await Harness.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "One", userId: null, CancellationToken.None);
        _ = await Harness.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Two", userId: null, CancellationToken.None);

        _ = await Harness.Holds.ReleaseAsync(first.Id, userId: null, notes: null, CancellationToken.None);

        Assert.Equal(SalesOrderStatus.OnHold, order.Status);
    }

    [Fact]
    public async Task Holds_RefusesToReleaseUnknownOrInactiveHoldsAndToleratesAMissingOrder()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);
        var hold = await Harness.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over limit", userId: null, CancellationToken.None);
        _ = await Harness.Holds.ReleaseAsync(hold.Id, userId: null, notes: null, CancellationToken.None);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Harness.Holds.ReleaseAsync(Guid.NewGuid(), userId: null, notes: null, CancellationToken.None));
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Harness.Holds.ReleaseAsync(hold.Id, userId: null, notes: null, CancellationToken.None));
        Assert.True(error.Errors.ContainsKey("status"));

        var orphan = new SalesOrderHold(Guid.NewGuid(), CreditStatuses.HoldTypeCreditLimit, "Orphan", SalesFixtures.Now);
        Harness.HoldRepository.Items.Add(orphan);
        var released = await Harness.Holds.ReleaseAsync(orphan.Id, userId: null, notes: null, CancellationToken.None);
        Assert.False(released.IsActive);
    }

    [Fact]
    public async Task CheckOrder_DoesNotPersistChangesPrematurely()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-10));
        var order = _scenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var withoutLimit = await Harness.Evaluator.CheckOrderAsync(order, CancellationToken.None);

        Assert.True(withoutLimit.Approved);
        Assert.Single(Harness.ProfileRepository.Added);
        Harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

        var withLimitScenario = new ReceivablesCoreScenario();
        _ = withLimitScenario.AddInvoice("INV-2", gross: 122m, due: Day.AddDays(-10));
        _ = withLimitScenario.AddLimit(100m);
        var limitedOrder = withLimitScenario.AddOrder(SalesOrderStatus.Draft, 100m);

        var withLimit = await withLimitScenario.Harness.Evaluator.CheckOrderAsync(limitedOrder, CancellationToken.None);

        Assert.False(withLimit.Approved);
        Assert.Equal(CreditStatuses.OrderOnHold, withLimit.Status);
        Assert.Single(withLimitScenario.Harness.ProfileRepository.Added);
        withLimitScenario.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
