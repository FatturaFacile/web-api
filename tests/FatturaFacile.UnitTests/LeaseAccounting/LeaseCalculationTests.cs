// <copyright file="LeaseCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaseAccounting.Contracts;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Application.LeaseAccounting.Reports;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.LeaseAccounting;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.LeaseAccounting;

/// <summary>The arithmetic, the rules and the maturity analysis of the leases.</summary>
public sealed class LeaseCalculationTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    [Theory]
    [InlineData("arrears", "11618.93")]
    [InlineData("advance", "11677.02")]
    public void Initial_MeasuresThePresentValueOfTheLiability(string timing, string expected)
    {
        var contract = Contract();
        contract.PaymentTiming = timing;

        var measured = LeaseMeasurer.Initial(contract);

        Assert.InRange(measured.Liability, decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture) - 0.02m, decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture) + 0.02m);
        Assert.Equal(12, measured.Lines.Count);
        Assert.Equal(0m, measured.Lines[^1].ClosingLiability);
        Assert.Equal(0m, measured.Lines[^1].RouClosing);
        Assert.Equal(12000m, measured.TotalUndiscounted);
        Assert.Equal(12000m, measured.Lines.Sum(l => l.Payment));
        Assert.Equal(measured.Liability, measured.Lines.Sum(l => l.Principal));
        Assert.Equal(measured.RightOfUse, measured.Lines.Sum(l => l.Depreciation));
    }

    [Fact]
    public void Initial_AddsCostsAndDeductsIncentives_AndClampsThePeriodDates()
    {
        var contract = Contract();
        contract.CommencementDate = new DateOnly(2026, 1, 31);
        contract.InitialDirectCosts = 100m;
        contract.IncentivesReceived = 40m;

        var measured = LeaseMeasurer.Initial(contract);

        Assert.Equal(measured.Liability + 60m, measured.RightOfUse);
        Assert.Equal(new DateOnly(2026, 2, 28), measured.Lines[1].PeriodStart);
        Assert.Equal(new DateOnly(2026, 2, 27), measured.Lines[0].PeriodEnd);
    }

    [Fact]
    public void Initial_AppliesEscalationFrequencyAndPurchaseOption()
    {
        var contract = Contract();
        contract.TermMonths = 24;
        contract.PaymentFrequency = "quarterly";
        contract.EscalationType = "fixed";
        contract.EscalationRatePercent = 10m;
        contract.PurchaseOptionReasonablyCertain = true;
        contract.PurchaseOptionPrice = 500m;
        contract.UsefulLifeMonths = 48;

        var measured = LeaseMeasurer.Initial(contract);

        Assert.Equal((4 * 1000m) + (4 * 1100m) + 500m, measured.TotalUndiscounted);
        Assert.Equal(1600m, measured.Lines[^1].Payment);
        Assert.True(measured.Lines[^1].RouClosing > 0m);
    }

    [Fact]
    public void Initial_RefusesAnAssetThatIsNotPositive_AndAnExemptLease()
    {
        var greedy = Contract();
        greedy.IncentivesReceived = 20000m;
        var exempt = Contract();
        exempt.Exemption = "short_term";

        Assert.Equal("incentives_received", Assert.Throws<FieldRuleViolationException>(() => LeaseMeasurer.Initial(greedy)).Field);
        Assert.Equal("exemption", Assert.Throws<FieldRuleViolationException>(() => LeaseMeasurer.Initial(exempt)).Field);
    }

    [Theory]
    [InlineData("extension", "extension_months")]
    [InlineData("too_long", "term_months")]
    [InlineData("multiple", "term_months")]
    [InlineData("option", "purchase_option_price")]
    [InlineData("life", "useful_life_months")]
    [InlineData("short_term", "exemption")]
    [InlineData("low_value_missing", "underlying_asset_value")]
    [InlineData("low_value_high", "exemption")]
    public void EnsureConsistent_RefusesContradictingTerms(string scenario, string field)
    {
        var contract = Contract();
        switch (scenario)
        {
            case "extension":
                contract.ExtensionReasonablyCertain = true;
                break;
            case "too_long":
                contract.TermMonths = 600;
                contract.ExtensionReasonablyCertain = true;
                contract.ExtensionMonths = 12;
                break;
            case "multiple":
                contract.TermMonths = 13;
                contract.PaymentFrequency = "quarterly";
                break;
            case "option":
                contract.PurchaseOptionReasonablyCertain = true;
                break;
            case "life":
                contract.PurchaseOptionReasonablyCertain = true;
                contract.PurchaseOptionPrice = 1m;
                contract.UsefulLifeMonths = 6;
                break;
            case "short_term":
                contract.TermMonths = 24;
                contract.Exemption = "short_term";
                break;
            case "low_value_missing":
                contract.Exemption = "low_value";
                break;
            default:
                contract.Exemption = "low_value";
                contract.UnderlyingAssetValue = 5000.01m;
                break;
        }

        Assert.Equal(field, Assert.Throws<FieldRuleViolationException>(() => LeaseMeasurer.EnsureConsistent(contract)).Field);
    }

    [Fact]
    public void Rules_RequireTheTermsOfANewLease_AndCheckTheirPrecision()
    {
        var failures = new List<ValidationFailure>();
        LeaseContractRules.Check(failures, new CreateLeaseCommand(), creating: true);
        var precision = new List<ValidationFailure>();
        LeaseContractRules.Check(precision, new CreateLeaseCommand { PaymentAmount = new Optional<decimal?>(1.001m), IncrementalBorrowingRatePercent = new Optional<decimal?>(101m) }, creating: false);

        Assert.Equal(
            ["asset_class", "commencement_date", "currency", "incremental_borrowing_rate_percent", "lessor_name", "payment_amount", "term_months", "title"],
            failures.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["payment_amount", "incremental_borrowing_rate_percent"], precision.Select(f => f.PropertyName));
    }

    [Fact]
    public void Rules_ApplyKeepsUnsentFields_AndClearsAnUnusedEscalation()
    {
        var contract = Contract();
        contract.EscalationRatePercent = 3m;

        LeaseContractRules.Apply(contract, new UpdateLeaseCommand { Title = new Optional<string?>("Renamed") });

        Assert.Equal(("Renamed", 12, 0m), (contract.Title, contract.TermMonths, contract.EscalationRatePercent));
    }

    [Fact]
    public void Maturity_SplitsPaymentsAndLiability()
    {
        var contract = Contract();
        contract.TermMonths = 84;
        var measured = LeaseMeasurer.Initial(contract);

        var row = LeaseMaturityCalculator.Row(contract, measured.Lines, Start);
        var totals = LeaseMaturityCalculator.Totals([row, row]);

        Assert.Equal(("12000.00", "48000.00", "24000.00", "84000.00"), (row.WithinOneYear, row.OneToFiveYears, row.OverFiveYears, row.TotalUndiscounted));
        Assert.Equal("168000.00", totals.TotalUndiscounted);
        Assert.Equal(row.TotalDiscounted, LeaseMaturityCalculator.Row(contract, measured.Lines, new DateOnly(2025, 1, 1)).TotalDiscounted);
        Assert.Equal(6, LeaseMaturityCalculator.ExemptPayments(contract, new DateOnly(2032, 6, 30)).Count());
    }

    private static LeaseContract Contract() => new()
    {
        Title = "Office",
        LessorName = "Lessor",
        AssetClass = "real_estate",
        CommencementDate = Start,
        TermMonths = 12,
        PaymentAmount = 1000m,
        IncrementalBorrowingRatePercent = 6m,
    };
}
