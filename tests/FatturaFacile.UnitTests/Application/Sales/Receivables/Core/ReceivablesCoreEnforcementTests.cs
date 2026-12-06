// <copyright file="ReceivablesCoreEnforcementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreEnforcementTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivablesHarness Harness => _scenario.Harness;

    [Fact]
    public async Task Enforcement_AllowsACustomerWithoutLimitAndWithoutHold()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 5000m);

        var decision = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.Order, 100m, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditOutcome.Ok, 0, null), (decision.Outcome, decision.Breaches.Count, decision.Reason));
    }

    [Fact]
    public async Task Enforcement_BlocksAnOrderAboveTheLimitWithTheExposureReason()
    {
        _ = _scenario.AddLimit(100m);
        _ = _scenario.AddInvoice("INV-1", gross: 122m);

        var decision = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.Order, 0m, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditOutcome.Block, "The exposure 122.00 exceeds the credit limit 100.00.", 122m, 100m), (decision.Outcome, decision.Reason, decision.Exposure, decision.Limit));
        Assert.Equal([CreditBreach.OverLimit], decision.Breaches);
    }

    [Fact]
    public async Task Enforcement_TheReactionPolicyDecidesWhatIsBlocked()
    {
        _ = _scenario.AddLimit(100m, CreditReactionPolicy.BlockDeliveryNote);
        _ = _scenario.AddInvoice("INV-1", gross: 122m);

        var order = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.Order, 0m, excludeOrderId: null, CancellationToken.None);
        var note = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.DeliveryNote, 0m, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditOutcome.Warning, CreditOutcome.Block), (order.Outcome, note.Outcome));
    }

    [Fact]
    public async Task Enforcement_ReportsTheOldestOverdueInvoice()
    {
        _ = _scenario.AddLimit(10000m, maxOverdueDays: 5);
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-10));

        var decision = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.Order, 0m, excludeOrderId: null, CancellationToken.None);

        Assert.Equal([CreditBreach.OverdueDays], decision.Breaches);
        Assert.Equal("The oldest overdue invoice is 10 days past due; 122.00 is overdue.", decision.Reason);
    }

    [Theory]
    [InlineData("Manual hold", "Manual hold")]
    [InlineData(null, "The customer is on credit hold.")]
    public async Task Enforcement_ACustomerOnCreditHoldIsBlockedEvenWithoutALimit(string? holdReason, string expected)
    {
        var profile = new CustomerCreditProfile(_scenario.Customer);
        profile.SetHold(hold: true, holdReason);
        Harness.ProfileRepository.Items.Add(profile);

        var decision = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.Order, 0m, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditOutcome.Block, expected), (decision.Outcome, decision.Reason));
        Assert.Equal([CreditBreach.CreditHold], decision.Breaches);
    }

    [Fact]
    public async Task Enforcement_AnActiveOverrideLetsTheOrderThrough()
    {
        _ = _scenario.AddLimit(100m);
        _ = _scenario.AddInvoice("INV-1", gross: 122m);
        _ = _scenario.AddOverride("order");

        var decision = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.Order, 0m, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditOutcome.Ok, true), (decision.Outcome, decision.Overridden));
    }

    [Fact]
    public async Task Enforcement_StaysWithinTheLimitWithoutAReason()
    {
        _ = _scenario.AddLimit(500m);
        _ = _scenario.AddInvoice("INV-1", gross: 122m);

        var decision = await Harness.Enforcement.EvaluateAsync(_scenario.Customer, CreditScope.Order, 100m, excludeOrderId: null, CancellationToken.None);

        Assert.Equal((CreditOutcome.Ok, null, 222m), (decision.Outcome, decision.Reason, decision.Exposure));
    }

    [Fact]
    public async Task StatusReader_SummarizesTheLimitTheExposureAndTheCover()
    {
        _ = _scenario.AddLimit(200m, insured: 100m);
        _ = _scenario.AddInvoice("INV-1", gross: 122m);
        _ = _scenario.AddOverride("delivery_note");

        var status = await Harness.StatusReader.StatusAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal((Day, "61.00", "78.00", 100m, 22m), (status.AsOf, status.UtilizationPercent, status.AvailableCredit, status.InsuredCover, status.UninsuredExposure));
        Assert.Equal((200m, 122m, 1), (status.Limit!.GrantedLimit, status.Exposure.TotalExposure, status.Overrides.Count));
        Assert.Equal((false, false, "ok"), (status.IsCreditHold, status.IsBlocked, status.Decision.Outcome));
    }

    [Fact]
    public async Task StatusReader_WithoutALimitOrExposureLeavesTheRatiosEmpty()
    {
        var status = await Harness.StatusReader.StatusAsync(_scenario.Customer, CancellationToken.None);

        Assert.Null(status.Limit);
        Assert.Equal((null, null, 0m, 0m), (status.UtilizationPercent, status.AvailableCredit, status.InsuredCover, status.UninsuredExposure));
        Assert.Empty(status.Overrides);
    }

    [Fact]
    public async Task StatusReader_ShowsABlockWhenTheCustomerIsOnHold()
    {
        var profile = new CustomerCreditProfile(_scenario.Customer);
        profile.SetHold(hold: true, "Manual hold");
        Harness.ProfileRepository.Items.Add(profile);
        _ = _scenario.AddFreePayment(500m);

        var status = await Harness.StatusReader.StatusAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal((true, true, "block"), (status.IsCreditHold, status.IsBlocked, status.Decision.Outcome));
        Assert.Equal(0m, status.UninsuredExposure);
    }
}
