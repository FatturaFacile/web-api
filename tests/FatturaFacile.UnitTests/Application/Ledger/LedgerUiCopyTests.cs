// <copyright file="LedgerUiCopyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerUiCopyTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task GetAsync_ReturnsTheUiKeysWithoutThePrefix()
    {
        var copy = await _harness.UiCopy.GetAsync(LocaleCode.Default, CancellationToken.None);

        var pair = Assert.Single(copy);
        Assert.Equal("title", pair.Key);
        Assert.Equal("Chart of accounts", pair.Value);
    }

    [Fact]
    public async Task GetAsync_RequestsTheUiGroupOfTheLocale()
    {
        _ = await _harness.UiCopy.GetAsync(LocaleCode.Default, CancellationToken.None);

        _harness.Translator.Verify(t => t.GetBundleAsync(LocaleCode.Default, LedgerUiCopy.Group, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public Task GetAsync_RejectsANullLocale() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.UiCopy.GetAsync(null!, CancellationToken.None));
}
