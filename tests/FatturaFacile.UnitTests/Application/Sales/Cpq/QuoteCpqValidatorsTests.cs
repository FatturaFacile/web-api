// <copyright file="QuoteCpqValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Cpq;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteCpqValidatorsTests
{
    private static readonly Guid Quote = Guid.NewGuid();

    [Fact]
    public void Approve_AcceptsNoReasonAndRefusesAnOverlongOne()
    {
        var validator = new ApproveQuoteApprovalCommandValidator();

        Assert.True(validator.Validate(new ApproveQuoteApprovalCommand(Quote)).IsValid);
        Assert.True(validator.Validate(new ApproveQuoteApprovalCommand(Quote, new string('x', 2000))).IsValid);
        Assert.Equal(["rejection_reason"], Fields(validator.Validate(new ApproveQuoteApprovalCommand(Quote, new string('x', 2001)))));
    }

    [Fact]
    public void Reject_RequiresAReasonOfAtMost2000Characters()
    {
        var validator = new RejectQuoteApprovalCommandValidator();

        Assert.True(validator.Validate(new RejectQuoteApprovalCommand(Quote, "Too cheap")).IsValid);
        Assert.Equal(["rejection_reason"], Fields(validator.Validate(new RejectQuoteApprovalCommand(Quote, null))));
        Assert.Equal(["rejection_reason"], Fields(validator.Validate(new RejectQuoteApprovalCommand(Quote, " "))));
        Assert.Equal(["rejection_reason"], Fields(validator.Validate(new RejectQuoteApprovalCommand(Quote, new string('x', 2001)))));
    }

    [Fact]
    public void Preview_RequiresASupportedLocale()
    {
        var validator = new PreviewQuotePdfQueryValidator();

        Assert.True(validator.Validate(new PreviewQuotePdfQuery(Quote, "de")).IsValid);
        Assert.Equal(["locale"], Fields(validator.Validate(new PreviewQuotePdfQuery(Quote, null))));
        Assert.Equal(["locale"], Fields(validator.Validate(new PreviewQuotePdfQuery(Quote, "es"))));
    }

    [Fact]
    public void Simulate_AcceptsEveryModeWithinItsRanges()
    {
        var validator = new SimulateQuoteMarginQueryValidator();

        Assert.True(validator.Validate(new SimulateQuoteMarginQuery(Quote, "discount_percent", 100m, null, null, null)).IsValid);
        Assert.True(validator.Validate(new SimulateQuoteMarginQuery(Quote, "target_margin_percent", 0m, 0m, 0m, 0.5m)).IsValid);
        Assert.True(validator.Validate(new SimulateQuoteMarginQuery(Quote, "target_total_price", 999_999_999_999m, 1m, 2m, 3m)).IsValid);
    }

    [Fact]
    public void Simulate_RequiresTheModeAndTheValue()
    {
        var validator = new SimulateQuoteMarginQueryValidator();

        Assert.Equal(["mode", "value"], Fields(validator.Validate(new SimulateQuoteMarginQuery(Quote, null, null, null, null, null))));
        Assert.Equal(["mode"], Fields(validator.Validate(new SimulateQuoteMarginQuery(Quote, "bogus", 1m, null, null, null))));
    }

    [Fact]
    public void Simulate_ChecksTheRangesOfEveryNumber()
    {
        var validator = new SimulateQuoteMarginQueryValidator();

        Assert.Equal(["value"], Fields(validator.Validate(new SimulateQuoteMarginQuery(Quote, "discount_percent", -1m, null, null, null))));
        Assert.Equal(["value"], Fields(validator.Validate(new SimulateQuoteMarginQuery(Quote, "discount_percent", 100.01m, null, null, null))));
        Assert.Equal(["value"], Fields(validator.Validate(new SimulateQuoteMarginQuery(Quote, "target_margin_percent", 101m, null, null, null))));
        Assert.Equal(["value"], Fields(validator.Validate(new SimulateQuoteMarginQuery(Quote, "target_total_price", 1_000_000_000_000m, null, null, null))));
        Assert.Equal(["surcharge_amount", "setup_cost", "cost_exchange_rate"], Fields(validator.Validate(new SimulateQuoteMarginQuery(Quote, "discount_percent", 1m, -1m, -1m, 0m))));
    }

    [Fact]
    public void Simulate_ReportsTheMessageOfTheRangeThatWasBroken()
    {
        var validator = new SimulateQuoteMarginQueryValidator();

        var percent = validator.Validate(new SimulateQuoteMarginQuery(Quote, "discount_percent", 101m, null, null, null));
        var price = validator.Validate(new SimulateQuoteMarginQuery(Quote, "target_total_price", 1_000_000_000_000m, null, null, null));

        Assert.Equal("The value field must not be greater than 100.", Assert.Single(percent.Errors).ErrorMessage);
        Assert.Equal("The value field must not be greater than 999999999999.", Assert.Single(price.Errors).ErrorMessage);
    }

    private static string[] Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
}
