// <copyright file="PresentationScaleResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PresentationScaleResolverTests
{
    private static readonly DateOnly Day = new(2026, 6, 30);

    private readonly ReportHarness _harness = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("EUR")]
    [InlineData(" eur ")]
    public async Task ResolveAsync_WithoutAForeignCurrencyKeepsTheAccountingCurrency(string? presentation)
    {
        var scale = await _harness.Scales.ResolveAsync(presentation, Day, CancellationToken.None);

        Assert.False(scale.Converted);
        Assert.Equal(("EUR", "EUR"), (scale.Accounting, scale.Currency));
    }

    [Fact]
    public async Task ResolveAsync_TranslatesAtTheRateOfTheDate()
    {
        _harness.AddUsdRate(Day, 2m);

        var scale = await _harness.Scales.ResolveAsync(" usd", Day, CancellationToken.None);

        Assert.True(scale.Converted);
        Assert.Equal(("EUR", "USD", 2m), (scale.Accounting, scale.Currency, scale.Rate));
    }

    [Fact]
    public async Task ResolveAsync_WithoutARateFails() =>
        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Scales.ResolveAsync("USD", Day, CancellationToken.None));
}
