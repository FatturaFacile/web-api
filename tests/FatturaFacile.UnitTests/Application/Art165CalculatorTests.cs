// <copyright file="Art165CalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The IRPEF and the foreign tax credit of art. 165 TUIR of the new frontier workers.</summary>
public sealed class Art165CalculatorTests
{
    private static readonly FrontierRules Rules = FrontierRules.Default;

    /// <summary>The franchigia and the social contributions come off the income, the IRPEF is charged by brackets and the Swiss tax is credited.</summary>
    [Fact]
    public void NewRegime_ChargesTheBrackets_AndCreditsTheSwissTax()
    {
        var input = new Art165Input(PayrollFrontierRegimes.New, 50000m, 3000m, 4000m, 1.05m) { TheoreticalTax100Chf = 5000m };

        var result = Art165Calculator.Calculate(input, Rules);

        Assert.True(result.Applicable);
        Assert.Equal("1.050000", result.ExchangeRate);
        Assert.Equal("52500.00", result.Income.GrossEur);
        Assert.Equal("3150.00", result.Income.SocialEur);
        Assert.Equal("10000.00", result.FranchigiaEur);
        Assert.Equal("39350.00", result.TaxableBaseEur);
        Assert.Equal("5000.00", result.SwissTax.Theoretical100Chf);
        Assert.Equal("80", result.SwissTax.SharePercent);
        Assert.Equal("4200.00", result.SwissTax.PaidEur);
        Assert.Equal("10412.50", result.Irpef.GrossDueEur);
        Assert.Equal("10412.50", result.Irpef.AttributableEur);
        Assert.Equal(3, result.Irpef.Brackets.Count);
        Assert.Equal(("0.00", "28000.00", "23", "6440.00"), (result.Irpef.Brackets[0].From, result.Irpef.Brackets[0].To, result.Irpef.Brackets[0].RatePercent, result.Irpef.Brackets[0].AmountEur));
        Assert.Equal(("28000.00", "50000.00", "35", "3972.50"), (result.Irpef.Brackets[1].From, result.Irpef.Brackets[1].To, result.Irpef.Brackets[1].RatePercent, result.Irpef.Brackets[1].AmountEur));
        Assert.Equal(("50000.00", null, "43", "0.00"), (result.Irpef.Brackets[2].From, result.Irpef.Brackets[2].To, result.Irpef.Brackets[2].RatePercent, result.Irpef.Brackets[2].AmountEur));
        Assert.Equal("4200.00", result.CreditArt165Eur);
        Assert.Equal("6212.50", result.ResidualIrpefEur);
        Assert.Equal("0.00", result.ExcessCreditEur);
        Assert.Empty(result.Warnings);
    }

    /// <summary>Other Italian income is taxed with the cross-border income and the credit is only the share attributable to the latter.</summary>
    [Fact]
    public void OtherIncome_RaisesTheBase()
    {
        var input = new Art165Input(PayrollFrontierRegimes.New, 50000m, 3000m, 4000m, 1.05m) { OtherIncomeEur = 1000m };

        var result = Art165Calculator.Calculate(input, Rules);

        Assert.Equal("39350.00", result.TaxableBaseEur);
        Assert.Equal("10762.50", result.Irpef.GrossDueEur);
    }

    /// <summary>The Italian tax credits reduce the IRPEF and never below zero.</summary>
    [Fact]
    public void ItalianTaxCredits_ReduceTheIrpef()
    {
        var input = new Art165Input(PayrollFrontierRegimes.New, 50000m, 3000m, 4000m, 1.05m) { ItalianTaxCreditsEur = 1000m };
        var huge = input with { ItalianTaxCreditsEur = 1_000_000m };

        Assert.Equal("9412.50", Art165Calculator.Calculate(input, Rules).Irpef.GrossDueEur);
        Assert.Equal("0.00", Art165Calculator.Calculate(huge, Rules).Irpef.GrossDueEur);
    }

    /// <summary>The credit is limited to the IRPEF due and the rest of the Swiss tax is reported as excess.</summary>
    [Fact]
    public void Credit_IsLimitedToTheIrpefDue()
    {
        var input = new Art165Input(PayrollFrontierRegimes.New, 200_000m, 0m, 100_000m, 1m);

        var result = Art165Calculator.Calculate(input, Rules);

        Assert.Equal("190000.00", result.TaxableBaseEur);
        Assert.Equal("74340.00", result.Irpef.GrossDueEur);
        Assert.Equal("74340.00", result.CreditArt165Eur);
        Assert.Equal("0.00", result.ResidualIrpefEur);
        Assert.Equal("25660.00", result.ExcessCreditEur);
        Assert.Equal("43", result.Irpef.Brackets[2].RatePercent);
        Assert.Equal("60200.00", result.Irpef.Brackets[2].AmountEur);
    }

    /// <summary>An income below the franchigia has no IRPEF and the whole Swiss tax is an excess.</summary>
    [Fact]
    public void IncomeBelowTheFranchigia_HasNoIrpef()
    {
        var input = new Art165Input(PayrollFrontierRegimes.New, 8000m, 424m, 480m, 1m);

        var result = Art165Calculator.Calculate(input, Rules);

        Assert.Equal("0.00", result.TaxableBaseEur);
        Assert.Equal("0.00", result.Irpef.GrossDueEur);
        Assert.Equal("0.00", result.Irpef.AttributableEur);
        Assert.Equal("0.00", result.CreditArt165Eur);
        Assert.Equal("480.00", result.ExcessCreditEur);
    }

    /// <summary>The old regime is taxed only in Switzerland: there is no Italian tax and no credit.</summary>
    [Fact]
    public void OldRegime_IsNotApplicable()
    {
        var input = new Art165Input(PayrollFrontierRegimes.Old, 50000m, 3000m, 4000m, 1.05m);

        var result = Art165Calculator.Calculate(input, Rules);

        Assert.False(result.Applicable);
        Assert.Equal("0.00", result.FranchigiaEur);
        Assert.Equal("0.00", result.TaxableBaseEur);
        Assert.Equal("0.00", result.CreditArt165Eur);
        Assert.Equal("0.00", result.ExcessCreditEur);
        Assert.Equal(["regime_not_applicable"], result.Warnings);
    }

    /// <summary>A scale of one bracket ends at the first bracket without limit.</summary>
    [Fact]
    public void Scale_StopsAtTheOpenBracket()
    {
        var rules = Rules with { IrpefBrackets = [new FrontierIrpefBracket(Upto: null, Rate: 10m)] };

        var result = Art165Calculator.Calculate(new Art165Input(PayrollFrontierRegimes.New, 20000m, 0m, 0m, 1m), rules);

        Assert.Equal("1000.00", result.Irpef.GrossDueEur);
        Assert.Single(result.Irpef.Brackets);
    }

    /// <summary>The calculator rejects missing arguments.</summary>
    [Fact]
    public void Calculate_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => Art165Calculator.Calculate(null!, Rules));
        Assert.Throws<ArgumentNullException>(() => Art165Calculator.Calculate(new Art165Input(PayrollFrontierRegimes.New, 1m, 0m, 0m, 1m), null!));
    }
}
