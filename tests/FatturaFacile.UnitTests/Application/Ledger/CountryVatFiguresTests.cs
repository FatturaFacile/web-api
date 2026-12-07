// <copyright file="CountryVatFiguresTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatFiguresTests
{
    private static readonly DateOnly March = new(2026, 3, 1);

    [Fact]
    public void FromLedger_GroupsTheLinesOfThePeriodByRate()
    {
        var figures = CountryVatFigures.FromLedger(Ledger(), March, new DateOnly(2026, 3, 31));

        Assert.Equal(
            [new VatRateAmount(0m, 500m, 0m), new VatRateAmount(7m, 1000m, 70m), new VatRateAmount(19m, 800m, 152m)],
            figures.Output);
        Assert.Equal([new VatRateAmount(19m, 500m, 95m)], figures.Input);
        Assert.Equal((222m, 95m, 2300m, 500m), (figures.OutputTax, figures.InputTax, figures.OutputBase, figures.InputBase));
        Assert.True(figures.Configured);
    }

    [Fact]
    public void OutputAt_FindsTheRateOrAnEmptyAmount()
    {
        var figures = CountryVatFigures.FromLedger(Ledger(), March, new DateOnly(2026, 3, 31));

        Assert.Equal(new VatRateAmount(19m, 800m, 152m), figures.OutputAt(19m));
        Assert.Equal(new VatRateAmount(5m, 0m, 0m), figures.OutputAt(5m));
    }

    [Fact]
    public void OutputExempt_AddsTheLinesWithoutARate()
    {
        var figures = CountryVatFigures.FromLedger(Ledger(), March, new DateOnly(2026, 3, 31));

        Assert.Equal(new VatRateAmount(0m, 500m, 0m), figures.OutputExempt());
    }

    [Fact]
    public void OutputOther_AddsTheTaxedRatesThatAreNotListed()
    {
        var figures = CountryVatFigures.FromLedger(Ledger(), March, new DateOnly(2026, 3, 31));

        Assert.Equal(new VatRateAmount(0m, 1000m, 70m), figures.OutputOther(19m));
        Assert.Equal(new VatRateAmount(0m, 0m, 0m), figures.OutputOther(19m, 7m));
    }

    [Fact]
    public void OutputOther_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CountryVatFigures.FromLedger(Ledger(), March, March).OutputOther(null!));

    [Fact]
    public void FromLedger_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CountryVatFigures.FromLedger(null!, March, March));

    [Fact]
    public void Merge_AddsTheAmountsOfTheSameRate()
    {
        var first = CountryReturnHarness.Figures([new VatRateAmount(21m, 100m, 21m)], [new VatRateAmount(21m, 50m, 10.5m)]);
        var second = CountryReturnHarness.Figures([new VatRateAmount(10m, 10m, 1m), new VatRateAmount(21m, 200m, 42m)], []);

        var merged = CountryVatFigures.Merge(March, new DateOnly(2026, 6, 30), [first, second]);

        Assert.Equal([new VatRateAmount(10m, 10m, 1m), new VatRateAmount(21m, 300m, 63m)], merged.Output);
        Assert.Equal([new VatRateAmount(21m, 50m, 10.5m)], merged.Input);
        Assert.Equal(new DateOnly(2026, 6, 30), merged.To);
        Assert.True(merged.Configured);
    }

    [Fact]
    public void Merge_IsNotConfiguredWhenAPartIsNotOrThereAreNoParts()
    {
        var open = CountryReturnHarness.Figures([], [], configured: false);

        Assert.False(CountryVatFigures.Merge(March, March, [open]).Configured);
        Assert.False(CountryVatFigures.Merge(March, March, []).Configured);
    }

    [Fact]
    public void Merge_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CountryVatFigures.Merge(March, March, null!));

    private static CountryVatLedger Ledger()
    {
        var output = new[]
        {
            CountryReturnHarness.Row(new DateOnly(2026, 3, 10), 190m, 0m, 1000m, 19m),
            CountryReturnHarness.Row(new DateOnly(2026, 3, 20), 70m, 0m, 1000m, 7m),
            CountryReturnHarness.Row(new DateOnly(2026, 3, 25), 0m, 0m, 500m, null),
            CountryReturnHarness.Row(new DateOnly(2026, 3, 28), 0m, 38m, 200m, 19m),
            CountryReturnHarness.Row(new DateOnly(2026, 4, 2), 10m, 0m, 100m, 19m),
        };
        var input = new[]
        {
            CountryReturnHarness.Row(new DateOnly(2026, 3, 12), 0m, 95m, 500m, 19m),
            CountryReturnHarness.Row(new DateOnly(2026, 4, 2), 0m, 10m, 100m, 19m),
        };
        return new CountryVatLedger(output, input, Configured: true);
    }
}
