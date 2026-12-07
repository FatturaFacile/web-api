// <copyright file="UnrealisedGainPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UnrealisedGainPolicyTests
{
    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task ResolveAsync_AnItalianTenantRecognisesTheGainByDefault() =>
        Assert.Equal(UnrealisedGainTreatments.Recognise, await _harness.Policy.ResolveAsync(CancellationToken.None));

    [Fact]
    public async Task ResolveAsync_ASwissTenantProvisionsTheGainByDefault()
    {
        _ = _harness.UseCountry("ch");

        Assert.Equal(UnrealisedGainTreatments.Provision, await _harness.Policy.ResolveAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_WithoutATenantTheCountryIsItaly()
    {
        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        Assert.Equal(UnrealisedGainTreatments.Recognise, await _harness.Policy.ResolveAsync(CancellationToken.None));

        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        Assert.Equal(UnrealisedGainTreatments.Recognise, await _harness.Policy.ResolveAsync(CancellationToken.None));
    }

    [Theory]
    [InlineData(UnrealisedGainTreatments.Provision)]
    [InlineData(UnrealisedGainTreatments.Suppress)]
    [InlineData(UnrealisedGainTreatments.Recognise)]
    public async Task ResolveAsync_AStoredTreatmentWinsOverTheCountry(string treatment)
    {
        var setting = new LedgerSetting();
        setting.SetGainTreatment(treatment);
        _harness.Ledger.LedgerSettings.Items.Add(setting);

        Assert.Equal(treatment, await _harness.Policy.ResolveAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_WithoutTheSwissImparityPrincipleTheGainIsRecognised()
    {
        _ = _harness.UseCountry("CH");
        var setting = new LedgerSetting();
        setting.SetEnforceImparity(false);
        setting.SetGainTreatment(UnrealisedGainTreatments.Provision);
        _harness.Ledger.LedgerSettings.Items.Add(setting);

        Assert.Equal(UnrealisedGainTreatments.Recognise, await _harness.Policy.ResolveAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_SettingsWithoutATreatmentFallBackToTheCountry()
    {
        _ = _harness.UseCountry("CH");
        _harness.Ledger.LedgerSettings.Items.Add(new LedgerSetting());

        Assert.Equal(UnrealisedGainTreatments.Provision, await _harness.Policy.ResolveAsync(CancellationToken.None));
    }
}
