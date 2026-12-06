// <copyright file="GetVatTaxSettingQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetVatTaxSettingQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ReturnsTheDefaultsForAnAccountantWhoseTenantNeverSavedThem()
    {
        _ = _harness.AddMembership(TenantRoles.Accountant);

        var dto = await CreateHandler().Handle(new GetVatTaxSettingQuery(), CancellationToken.None);

        Assert.Equal("effective", dto.Regime);
    }

    [Fact]
    public async Task Handle_ReturnsTheStoredSettings()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
        var setting = new VatTaxSetting();
        setting.Apply(setting.ToValues() with { Periodicity = "quarterly" });
        _harness.VatSettings.Items.Add(setting);

        var dto = await CreateHandler().Handle(new GetVatTaxSettingQuery(), CancellationToken.None);

        Assert.Equal("quarterly", dto.Periodicity);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new GetVatTaxSettingQuery(), CancellationToken.None));
    }

    private GetVatTaxSettingQueryHandler CreateHandler() => new(_harness.VatSettings, _harness.Access);
}
