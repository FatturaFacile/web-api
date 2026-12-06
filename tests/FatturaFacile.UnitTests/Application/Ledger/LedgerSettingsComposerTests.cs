// <copyright file="LedgerSettingsComposerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerSettingsComposerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task ComposeAsync_DescribesAnItalianTenantWithoutSettings()
    {
        var dto = await _harness.Composer.ComposeAsync(CancellationToken.None);

        Assert.Equal(PostingAccountRoles.All.Count, dto.PostingAccounts.Count);
        Assert.False(dto.ManualJournalApprovalRequired);
        Assert.Null(dto.ManualJournalApprovalThreshold);
        Assert.Null(dto.FxUnrealisedGainProvisionAccountId);
        Assert.False(dto.EnforceSwissImparityPrinciple);
        Assert.Equal(UnrealisedGainTreatments.Recognise, dto.UnrealisedGainTreatment);
    }

    [Fact]
    public async Task ComposeAsync_DescribesASwissTenantWithoutSettings()
    {
        var composer = ComposerFor(new Tenant("Alpi", "Alpi SA", "ch"));

        var dto = await composer.ComposeAsync(CancellationToken.None);

        Assert.True(dto.EnforceSwissImparityPrinciple);
        Assert.Equal(UnrealisedGainTreatments.Provision, dto.UnrealisedGainTreatment);
    }

    [Fact]
    public async Task ComposeAsync_ReportsTheStoredSettings()
    {
        var provision = _harness.AddAccount("2900", type: LedgerAccountTypes.Liability);
        var setting = new LedgerSetting();
        setting.SetApprovalRequired(required: true);
        setting.SetApprovalThreshold(1000m);
        setting.SetFxProvisionAccount(provision.Id);
        setting.SetEnforceImparity(enforce: false);
        setting.SetGainTreatment(UnrealisedGainTreatments.Suppress);
        _harness.LedgerSettings.Items.Add(setting);

        var dto = await _harness.Composer.ComposeAsync(CancellationToken.None);

        Assert.True(dto.ManualJournalApprovalRequired);
        Assert.Equal("1000.0000", dto.ManualJournalApprovalThreshold);
        Assert.Equal(provision.Id, dto.FxUnrealisedGainProvisionAccountId);
        Assert.False(dto.EnforceSwissImparityPrinciple);
        Assert.Equal(UnrealisedGainTreatments.Suppress, dto.UnrealisedGainTreatment);
    }

    [Fact]
    public async Task ComposeAsync_UsesTheDefaultTreatmentWhenTheStoredOneIsEmptyOrImparityIsOff()
    {
        var swiss = new Tenant("Alpi", "Alpi SA", "CH");
        var composer = ComposerFor(swiss);
        var setting = new LedgerSetting();
        setting.SetEnforceImparity(enforce: false);
        _harness.LedgerSettings.Items.Add(setting);

        var dto = await composer.ComposeAsync(CancellationToken.None);

        Assert.Equal(UnrealisedGainTreatments.Recognise, dto.UnrealisedGainTreatment);
    }

    [Fact]
    public async Task ComposeAsync_FallsBackToTheResolvedProvisionAccount()
    {
        var provision = _harness.AddAccount("2900", type: LedgerAccountTypes.Equity);
        _harness.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.FxUnrealisedGainProvision, provision.Id));
        _harness.LedgerSettings.Items.Add(new LedgerSetting());

        var dto = await _harness.Composer.ComposeAsync(CancellationToken.None);

        Assert.Equal(provision.Id, dto.FxUnrealisedGainProvisionAccountId);
        var role = dto.PostingAccounts[PostingAccountRoles.FxUnrealisedGainProvision];
        Assert.Equal((provision.Id, "2900", "Account 2900", "settings"), (role.AccountId, role.AccountCode, role.AccountName, role.Source));
    }

    [Fact]
    public async Task ComposeAsync_RejectsAnUnknownTenant()
    {
        var provider = new Mock<ITenantProvider>();
        provider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var composer = new LedgerSettingsComposer(_harness.LedgerSettings, _harness.Tenants, provider.Object, _harness.Resolver);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => composer.ComposeAsync(CancellationToken.None));
    }

    private LedgerSettingsComposer ComposerFor(Tenant tenant)
    {
        var tenants = new InMemoryRepository<Tenant>(tenant);
        var provider = new Mock<ITenantProvider>();
        provider.SetupGet(t => t.TenantId).Returns(tenant.Id);
        return new LedgerSettingsComposer(_harness.LedgerSettings, tenants, provider.Object, _harness.Resolver);
    }
}
