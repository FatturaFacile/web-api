// <copyright file="SwissVatTaxpayerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class SwissVatTaxpayerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public void Uid_PrefersTheConfigurationThenTheTenant()
    {
        var empty = SwissVatConfigValues.Defaults;
        Assert.Null(SwissVatTaxpayer.Uid(empty, null));
        _world.Tenant.SetFiscalIdentifiers(null, "VAT-1", null);
        Assert.Equal("VAT-1", SwissVatTaxpayer.Uid(empty, _world.Tenant));
        _world.Tenant.SetFiscalIdentifiers(null, "VAT-1", "UID-1");
        Assert.Equal("UID-1", SwissVatTaxpayer.Uid(empty, _world.Tenant));
        Assert.Equal("CFG", SwissVatTaxpayer.Uid(empty with { UidMwst = "CFG" }, _world.Tenant));
        Assert.Throws<ArgumentNullException>(() => SwissVatTaxpayer.Uid(null!, null));
    }

    [Fact]
    public async Task FindAndName_DescribeTheTenantOfTheRequest()
    {
        Assert.Same(_world.Tenant, await _world.Taxpayer.FindAsync(CancellationToken.None));
        Assert.Equal("Muster SA", SwissVatTaxpayer.Name(_world.Tenant));
        Assert.Equal(string.Empty, SwissVatTaxpayer.Name(null));

        _world.TenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        Assert.Null(await _world.Taxpayer.FindAsync(CancellationToken.None));
    }
}
