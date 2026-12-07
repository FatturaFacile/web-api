// <copyright file="BankLedgerAccountResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankLedgerAccountResolverTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task FindByIban_NormalizesTheIbanAndPrefersAnActiveAccount()
    {
        var inactive = _harness.AddBank(isActive: false);
        var active = _harness.AddBank();

        var found = await _harness.Resolver.FindByIbanAsync("ch93 0076 2011 6238 5295 7", CancellationToken.None);

        Assert.Same(active, found);
        Assert.NotSame(inactive, found);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("CH0000")]
    public async Task FindByIban_ReturnsNothingForAnEmptyOrUnknownIban(string? iban) =>
        Assert.Null(await _harness.Resolver.FindByIbanAsync(iban, CancellationToken.None));

    [Fact]
    public async Task LedgerAccountOf_ReturnsTheLinkedLedgerAccount()
    {
        var linked = _harness.AddBank();
        var unlinked = _harness.AddBank("CH5604835012345678009", linked: false);

        Assert.Equal(_harness.Bank.Id, await _harness.Resolver.LedgerAccountOfAsync(linked.Id, CancellationToken.None));
        Assert.Null(await _harness.Resolver.LedgerAccountOfAsync(unlinked.Id, CancellationToken.None));
        Assert.Null(await _harness.Resolver.LedgerAccountOfAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Null(await _harness.Resolver.LedgerAccountOfAsync(null, CancellationToken.None));
    }

    [Fact]
    public async Task DefaultLedgerAccount_PicksTheDefaultOrTheOnlyLinkedAccount()
    {
        Assert.Null(await _harness.Resolver.DefaultLedgerAccountAsync(CancellationToken.None));

        _ = _harness.AddBank(isDefault: false);
        Assert.Equal(_harness.Bank.Id, await _harness.Resolver.DefaultLedgerAccountAsync(CancellationToken.None));

        _ = _harness.AddBank("CH5604835012345678009", isDefault: false);
        Assert.Null(await _harness.Resolver.DefaultLedgerAccountAsync(CancellationToken.None));

        _ = _harness.AddBank("CH4431999123000889012", isDefault: true);
        Assert.Equal(_harness.Bank.Id, await _harness.Resolver.DefaultLedgerAccountAsync(CancellationToken.None));
    }

    [Fact]
    public async Task DefaultLedgerAccount_IgnoresInactiveAndUnlinkedAccounts()
    {
        _ = _harness.AddBank(isActive: false);
        _ = _harness.AddBank("CH5604835012345678009", linked: false);

        Assert.Null(await _harness.Resolver.DefaultLedgerAccountAsync(CancellationToken.None));
    }
}
