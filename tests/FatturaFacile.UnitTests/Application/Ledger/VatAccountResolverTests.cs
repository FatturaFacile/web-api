// <copyright file="VatAccountResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatAccountResolverTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task EffectiveAsync_AddsTheAccountsOfTheVatCodesToTheConfiguredOnes()
    {
        var own = Guid.NewGuid();
        var code = new LedgerVatCode("X22", null, "IT", 22m);
        code.SetTaxAccounts(own, own);
        _harness.VatCodes.Items.Add(code);
        var values = new VatTaxSetting().ToValues() with { OutputVatAccountIds = [_harness.OutputVat.Id.ToString()] };

        var effective = await _harness.Accounts.EffectiveAsync(values, "IT", CancellationToken.None);

        Assert.Equal([_harness.OutputVat.Id.ToString(), own.ToString()], effective.OutputVatAccountIds);
        Assert.Equal([own.ToString()], effective.InputVatAccountIds);
    }

    [Theory]
    [InlineData("CH", 1, 1)]
    [InlineData("IT", 0, 1)]
    [InlineData("DE", 0, 0)]
    public async Task EffectiveAsync_FallsBackToTheStandardAccountsOfTheCountry(string country, int inputs, int outputs)
    {
        var effective = await _harness.Accounts.EffectiveAsync(new VatTaxSetting().ToValues(), country, CancellationToken.None);

        Assert.Equal(inputs, effective.InputVatAccountIds.Count);
        Assert.Equal(outputs, effective.OutputVatAccountIds.Count);
    }

    [Fact]
    public async Task EffectiveAsync_WithoutACountryUsesTheOneOfTheTenant()
    {
        var effective = await _harness.Accounts.EffectiveAsync(new VatTaxSetting().ToValues(), country: null, CancellationToken.None);

        Assert.Equal([_harness.OutputVat.Id.ToString()], effective.OutputVatAccountIds);
    }

    [Fact]
    public Task EffectiveAsync_RefusesMissingSettings() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Accounts.EffectiveAsync(null!, "IT", CancellationToken.None));
}
