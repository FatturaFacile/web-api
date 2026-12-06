// <copyright file="PostingAccountResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PostingAccountResolverTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task ResolveAllAsync_ResolvesNothingForAFreshTenant()
    {
        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        Assert.Equal(PostingAccountRoles.All.Count, resolved.Count);
        Assert.All(resolved.Values, r => Assert.Null(r.Account));
        Assert.All(resolved.Values, r => Assert.Null(r.Source));
    }

    [Fact]
    public async Task ResolveAllAsync_PrefersTheAccountChosenInTheSettings()
    {
        var chosen = _harness.AddAccount("4000", type: LedgerAccountTypes.Revenue);
        _ = _harness.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        _harness.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.SalesRevenue, chosen.Id));
        _harness.SetAccountPreferences(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = "4100" });

        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        var sales = resolved[PostingAccountRoles.SalesRevenue];
        Assert.Equal((chosen, PostingAccountResolver.SettingsSource), (sales.Account, sales.Source));
    }

    [Fact]
    public async Task ResolveAllAsync_FallsBackToTheAccountCodeOfThePreferences()
    {
        var preferred = _harness.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        _harness.SetAccountPreferences(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = "4100", ["cost_account_code"] = "9999" });

        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        var sales = resolved[PostingAccountRoles.SalesRevenue];
        Assert.Equal((preferred, PostingAccountResolver.PreferencesSource), (sales.Account, sales.Source));
        Assert.Null(resolved[PostingAccountRoles.PurchaseExpense].Account);
    }

    [Fact]
    public async Task ResolveAllAsync_IgnoresAnInactivePreferredAccount()
    {
        var preferred = _harness.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        preferred.SetActive(active: false);
        _harness.SetAccountPreferences(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = "4100" });

        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        Assert.Null(resolved[PostingAccountRoles.SalesRevenue].Account);
    }

    [Fact]
    public async Task ResolveAllAsync_SkipsThePreferencesWithoutATenant()
    {
        _ = _harness.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        _harness.SetAccountPreferences(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = "4100" });

        var resolved = await _harness.Resolver.ResolveAllAsync(tenant: null, CancellationToken.None);

        Assert.Null(resolved[PostingAccountRoles.SalesRevenue].Account);
    }

    [Fact]
    public async Task ResolveAllAsync_IgnoresABlankOrMissingPreference()
    {
        _ = _harness.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        _harness.SetAccountPreferences(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = string.Empty });

        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        Assert.Null(resolved[PostingAccountRoles.SalesRevenue].Account);
    }

    [Fact]
    public async Task ResolveAllAsync_FallsThroughWhenTheChosenAccountIsGone()
    {
        _harness.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.Payables, Guid.NewGuid()));

        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        Assert.Null(resolved[PostingAccountRoles.Payables].Account);
    }

    [Fact]
    public async Task ResolveAllAsync_UsesTheProvisionAccountOfThePolicyForTheProvisionRole()
    {
        var provision = _harness.AddAccount("2900", type: LedgerAccountTypes.Liability);
        var setting = new LedgerSetting();
        setting.SetFxProvisionAccount(provision.Id);
        _harness.LedgerSettings.Items.Add(setting);

        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        Assert.Equal((provision, "settings"), (resolved[PostingAccountRoles.FxUnrealisedGainProvision].Account, resolved[PostingAccountRoles.FxUnrealisedGainProvision].Source));
        Assert.Null(resolved[PostingAccountRoles.FxUnrealisedGain].Account);
    }

    [Fact]
    public async Task ResolveAllAsync_IgnoresAPolicyProvisionAccountThatIsGone()
    {
        var setting = new LedgerSetting();
        setting.SetFxProvisionAccount(Guid.NewGuid());
        _harness.LedgerSettings.Items.Add(setting);

        var resolved = await _harness.Resolver.ResolveAllAsync(_harness.Tenant, CancellationToken.None);

        Assert.Null(resolved[PostingAccountRoles.FxUnrealisedGainProvision].Account);
    }
}
