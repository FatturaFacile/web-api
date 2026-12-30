// <copyright file="CurrencyRevaluationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Positions;
using FatturaFacile.Application.Currencies.Revaluations;
using FatturaFacile.Application.Currencies.Settings;
using FatturaFacile.Application.Treasury.SddReturns;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>The pure rules of the currency revaluation, the VAT rate policy and the returned direct debits.</summary>
public sealed class CurrencyRevaluationRulesTests
{
    [Theory]
    [InlineData("100", "90", 0.95, "gain", "5.00")]
    [InlineData("100", "90", 0.85, "loss", "-5.00")]
    [InlineData("100", "95", 0.95, "neutral", "0.00")]
    public void Revalue_ClassifiesTheDifferenceOfAPosition(string balance, string book, double rate, string result, string difference)
    {
        var position = new CurrencyPosition(CurrencyRevaluationLineTypes.Bank, "usd", "IBAN", Guid.NewGuid(), decimal.Parse(balance, System.Globalization.CultureInfo.InvariantCulture), decimal.Parse(book, System.Globalization.CultureInfo.InvariantCulture));

        var line = UnrealizedFxCalculator.Revalue(position, Math.Round((decimal)rate, 8, MidpointRounding.ToEven), UnrealisedGainTreatments.Provision);

        Assert.Equal(("USD", result, difference), (line.Currency, line.Result, line.Difference.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void Revalue_AppliesTheGainTreatmentToGainsOnly()
    {
        var gain = new CurrencyPosition(CurrencyRevaluationLineTypes.Bank, "USD", "A", null, 100m, 90m);
        var loss = new CurrencyPosition(CurrencyRevaluationLineTypes.Bank, "USD", "B", null, 100m, 99m);

        var gained = UnrealizedFxCalculator.Revalue(gain, 0.95m, UnrealisedGainTreatments.Provision);
        var lost = UnrealizedFxCalculator.Revalue(loss, 0.95m, UnrealisedGainTreatments.Provision);

        Assert.Equal(UnrealisedGainTreatments.Provision, gained.Treatment);
        Assert.Equal(UnrealisedGainTreatments.Recognise, lost.Treatment);
        Assert.Throws<ArgumentException>(() => UnrealizedFxCalculator.Revalue(gain, 1m, " "));
        Assert.Throws<ArgumentNullException>(() => UnrealizedFxCalculator.Revalue(null!, 1m, UnrealisedGainTreatments.Recognise));
    }

    [Fact]
    public void Totals_SplitTheGainsBetweenRecognisedAndDeferred()
    {
        var lines = new[]
        {
            UnrealizedFxCalculator.Revalue(new CurrencyPosition(CurrencyRevaluationLineTypes.Bank, "USD", "A", null, 100m, 90m), 0.95m, UnrealisedGainTreatments.Recognise),
            UnrealizedFxCalculator.Revalue(new CurrencyPosition(CurrencyRevaluationLineTypes.Cash, "GBP", "B", null, 100m, 90m), 0.96m, UnrealisedGainTreatments.Provision),
            UnrealizedFxCalculator.Revalue(new CurrencyPosition(CurrencyRevaluationLineTypes.Bank, "CHF", "C", null, 100m, 100m), 0.98m, UnrealisedGainTreatments.Recognise),
        };

        var totals = UnrealizedFxCalculator.Totals(lines);

        Assert.Equal((11m, 2m, 9m, 5m, 6m), (totals.TotalGain, totals.TotalLoss, totals.NetResult, totals.RecognisedGain, totals.DeferredGain));
        Assert.Throws<ArgumentNullException>(() => UnrealizedFxCalculator.Totals(null!));
    }

    [Theory]
    [InlineData("2026-03-31", CurrencyRevaluationPeriodTypes.Monthly, true)]
    [InlineData("2026-03-30", CurrencyRevaluationPeriodTypes.Monthly, false)]
    [InlineData("2026-02-28", CurrencyRevaluationPeriodTypes.Monthly, true)]
    [InlineData("2026-03-31", CurrencyRevaluationPeriodTypes.Quarterly, true)]
    [InlineData("2026-04-30", CurrencyRevaluationPeriodTypes.Quarterly, false)]
    [InlineData("2026-12-31", CurrencyRevaluationPeriodTypes.Annual, true)]
    public void IsValidEnd_RequiresTheLastDayOfThePeriod(string day, string type, bool expected) =>
        Assert.Equal(expected, RevaluationPeriods.IsValidEnd(DateOnly.Parse(day, System.Globalization.CultureInfo.InvariantCulture), type));

    [Fact]
    public void VatPolicy_KnowsTheSwissAndTheOtherRules()
    {
        var now = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        Assert.True(CurrencyVatPolicy.IsSwiss("ch"));
        Assert.True(CurrencyVatPolicy.IsSwiss("LI"));
        Assert.False(CurrencyVatPolicy.IsSwiss("IT"));
        Assert.Equal([CurrencyVatRateMethods.EstvMonthly, CurrencyVatRateMethods.Daily], CurrencyVatPolicy.AllowedMethods("CH"));
        Assert.Equal([CurrencyVatRateMethods.Ecb, CurrencyVatRateMethods.Daily], CurrencyVatPolicy.AllowedMethods("IT"));
        Assert.True(CurrencyVatPolicy.CanChange("IT", now.AddDays(-1), now));
        Assert.True(CurrencyVatPolicy.CanChange("CH", lastChange: null, now));
        Assert.True(CurrencyVatPolicy.CanChange("CH", now.AddMonths(-3), now));
        Assert.False(CurrencyVatPolicy.CanChange("CH", now.AddMonths(-2), now));
    }

    [Theory]
    [InlineData("MD01", "revoke")]
    [InlineData("AC04", "revoke")]
    [InlineData("AC06", "suspend")]
    [InlineData("AG01", "suspend")]
    [InlineData("AM04", null)]
    public void MandateActionOf_MapsTheReasonToWhatHappensToTheMandate(string code, string? expected) =>
        Assert.Equal(expected, SddReturnRules.MandateActionOf(code));

    [Theory]
    [InlineData("AM04", true)]
    [InlineData("MS03", true)]
    [InlineData("am04", false)]
    [InlineData("AM0", false)]
    [InlineData("A1M4", false)]
    [InlineData("AMXX", false)]
    [InlineData(null, false)]
    public void IsReasonCode_RequiresTwoLettersAndTwoDigits(string? code, bool expected) =>
        Assert.Equal(expected, SddReturnRules.IsReasonCode(code));
}
