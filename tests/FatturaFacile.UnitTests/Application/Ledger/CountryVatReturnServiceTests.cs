// <copyright file="CountryVatReturnServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatReturnServiceTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Fact]
    public async Task BuildAsync_FillsTheUstvaFromThePostedVatLines()
    {
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m, 19m);
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 12), 1000m, 7m);
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 4, 2), 1000m, 19m);
        _ = await _harness.Vat.PostPurchaseAsync(new DateOnly(2026, 3, 11), 500m, 19m);

        var vatReturn = await _harness.Returns.BuildAsync(CountryVatForms.Ustva, March, EndOfMarch, 0m, CancellationToken.None);
        var standard = vatReturn.Boxes.Single(b => string.Equals(b.Code, "81", StringComparison.Ordinal));

        Assert.Equal(("DE", "ustva", "2026-03-01", "2026-03-31"), (vatReturn.Country, vatReturn.Form, vatReturn.From, vatReturn.To));
        Assert.False(string.IsNullOrEmpty(vatReturn.Currency));
        Assert.Equal((1000m, 190m), (standard.Base, standard.Amount));
        Assert.Equal(70m, vatReturn.Boxes.Single(b => string.Equals(b.Code, "86", StringComparison.Ordinal)).Amount);
        Assert.Equal(95m, vatReturn.Boxes.Single(b => string.Equals(b.Code, "66", StringComparison.Ordinal)).Amount);
        Assert.Equal((260m, 95m, 165m, 0m), (vatReturn.OutputVat, vatReturn.InputVat, vatReturn.Payable, vatReturn.Credit));
        Assert.Empty(vatReturn.Warnings);
    }

    [Fact]
    public async Task BuildAsync_SetsTheCreditAgainstTheVatDueInEveryPeriodicForm()
    {
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m, 21m);

        var spanish = await _harness.Returns.BuildAsync(CountryVatForms.Modelo303, March, EndOfMarch, 10m, CancellationToken.None);
        var french = await _harness.Returns.BuildAsync(CountryVatForms.Ca3, March, EndOfMarch, 10m, CancellationToken.None);

        Assert.Equal((200m, 0m), (spanish.Payable, spanish.Credit));
        Assert.Equal((200m, 0m), (french.Payable, french.Credit));
        Assert.Equal(210m, spanish.Boxes.Single(b => string.Equals(b.Code, "09", StringComparison.Ordinal)).Amount);
        Assert.Equal(10m, french.Boxes.Single(b => string.Equals(b.Code, "22", StringComparison.Ordinal)).Amount);
    }

    [Fact]
    public async Task BuildAsync_WithoutVatSettingsReportsThatTheAccountsAreMissing()
    {
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var vatReturn = await _harness.Returns.BuildAsync(CountryVatForms.Ca3, March, EndOfMarch, 0m, CancellationToken.None);

        Assert.Equal(CountryVatReturnFactory.NotConfigured, Assert.Single(vatReturn.Warnings));
        // The output side falls back to the standard account 2200; no standard input account exists.
        Assert.Equal((220m, 0m), (vatReturn.OutputVat, vatReturn.InputVat));
    }

    [Fact]
    public Task BuildAsync_RefusesTheAnnualForm() =>
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _harness.Returns.BuildAsync(CountryVatForms.Modelo390, March, EndOfMarch, 0m, CancellationToken.None));

    [Fact]
    public Task BuildAsync_RejectsANullForm() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Returns.BuildAsync(null!, March, EndOfMarch, 0m, CancellationToken.None));

    [Fact]
    public async Task YearAsync_SumsTheYearAndSplitsItIntoQuarters()
    {
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m, 21m);
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 5, 5), 500m, 21m);
        _ = await _harness.Vat.PostPurchaseAsync(new DateOnly(2026, 11, 5), 1000m, 21m);

        var summary = await _harness.Returns.YearAsync(2026, CancellationToken.None);

        Assert.Equal(("modelo-390", "2026-01-01", "2026-12-31"), (summary.Form, summary.From, summary.To));
        Assert.Equal((315m, 210m), (summary.Boxes.Single(b => string.Equals(b.Code, "09", StringComparison.Ordinal)).Amount, summary.Boxes.Single(b => string.Equals(b.Code, "29", StringComparison.Ordinal)).Amount));
        Assert.Equal([210m, 105m, 0m, -210m], new[] { "T1", "T2", "T3", "T4" }.Select(code => summary.Boxes.Single(b => string.Equals(b.Code, code, StringComparison.Ordinal)).Amount));
        Assert.Equal((105m, 0m), (summary.Payable, summary.Credit));
    }
}
