// <copyright file="CreditRiskAssessorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Credit;

public sealed class CreditRiskAssessorTests
{
    private readonly CreditManagementHarness _harness = new();

    [Fact]
    public async Task Assess_WithoutAnyData_IsLowRiskWithTheSixFactors()
    {
        var customer = _harness.AddCustomer();

        var risk = await _harness.Assessor.AssessAsync(customer.Id, CancellationToken.None);

        Assert.Equal((customer.Id, 0, "low", false), (risk.CustomerId, risk.Score, risk.Rating, risk.Blocked));
        Assert.Equal(["credit_utilization", "overdue_share", "max_days_past_due", "payment_lateness_days", "uninsured_share", "credit_block"], risk.Factors.Select(f => f.Key));
        Assert.All(risk.Factors, factor => Assert.Equal(0m, factor.Points));
        Assert.Null(risk.Factors[0].Value);
    }

    [Fact]
    public async Task Assess_WithAnOverdueItem_ScoresTheOverdueUninsuredAndAgeFactors()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddLimit(customer.Id, 1000m);
        _ = _harness.AddOpenItem(customer.Id, open: 600m, daysPastDue: 60);

        var risk = await _harness.Assessor.AssessAsync(customer.Id, CancellationToken.None);

        var factors = risk.Factors.ToDictionary(f => f.Key, f => f);
        Assert.Equal(("60.00", 0m), (factors["credit_utilization"].Value, factors["credit_utilization"].Points));
        Assert.Equal(("100.00", 25m), (factors["overdue_share"].Value, factors["overdue_share"].Points));
        Assert.Equal(("60", 12.5m), (factors["max_days_past_due"].Value, factors["max_days_past_due"].Points));
        Assert.Equal(("100.00", 5m), (factors["uninsured_share"].Value, factors["uninsured_share"].Points));
        Assert.Equal(("0", 0m), (factors["credit_block"].Value, factors["credit_block"].Points));
        Assert.Equal((43, "medium"), (risk.Score, risk.Rating));
    }

    [Fact]
    public async Task Assess_AboveTheLimit_ScoresTheUtilization()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddLimit(customer.Id, 400m);
        _ = _harness.AddOpenItem(customer.Id, open: 500m, daysPastDue: 0);

        var risk = await _harness.Assessor.AssessAsync(customer.Id, CancellationToken.None);

        var utilization = risk.Factors[0];
        Assert.Equal(("125.00", 25m), (utilization.Value, utilization.Points));
    }

    [Fact]
    public async Task Assess_AveragesTheLatenessOfTheItemsPaidInTheLastYear()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddPaidItem(customer.Id, dueDaysAgo: 20, paidDaysAgo: 10, sequence: 1);
        _ = _harness.AddPaidItem(customer.Id, dueDaysAgo: 5, paidDaysAgo: 5, sequence: 2);
        _ = _harness.AddPaidItem(customer.Id, dueDaysAgo: 30, paidDaysAgo: 40, sequence: 3);
        _ = _harness.AddPaidItem(customer.Id, dueDaysAgo: 500, paidDaysAgo: 400, sequence: 4);

        var risk = await _harness.Assessor.AssessAsync(customer.Id, CancellationToken.None);

        var lateness = risk.Factors.Single(f => string.Equals(f.Key, "payment_lateness_days", StringComparison.Ordinal));
        Assert.Equal(("3.33", 0.83m), (lateness.Value, lateness.Points));
    }

    [Fact]
    public async Task Assess_OfABlockedCustomer_AddsTheCreditBlockPoints()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddLimit(customer.Id, 400m, reaction: CreditReactionPolicy.BlockOrder);
        _ = _harness.AddOpenItem(customer.Id, open: 500m, daysPastDue: 0);

        var risk = await _harness.Assessor.AssessAsync(customer.Id, CancellationToken.None);

        Assert.True(risk.Blocked);
        var block = risk.Factors.Single(f => string.Equals(f.Key, "credit_block", StringComparison.Ordinal));
        Assert.Equal(("1", 5m), (block.Value, block.Points));
    }

    [Fact]
    public async Task Assess_OfACriticalCustomer_RatesItCritical()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddLimit(customer.Id, 100m, reaction: CreditReactionPolicy.BlockOrder);
        _ = _harness.AddOpenItem(customer.Id, open: 900m, daysPastDue: 200);
        _ = _harness.AddPaidItem(customer.Id, dueDaysAgo: 100, paidDaysAgo: 10, sequence: 2);

        var risk = await _harness.Assessor.AssessAsync(customer.Id, CancellationToken.None);

        Assert.True(risk.Score >= 75);
        Assert.Equal("critical", risk.Rating);
    }
}
