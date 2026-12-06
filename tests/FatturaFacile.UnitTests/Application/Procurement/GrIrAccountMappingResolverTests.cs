// <copyright file="GrIrAccountMappingResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrAccountMappingResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ResolveAsync_AnUnknownTenantUsesTheOicDefaults()
    {
        var set = await _harness.Service<GrIrAccountMappingResolver>().ResolveAsync(_harness.Tenant, CancellationToken.None);

        Assert.Equal(("oic", "2010", "2020", GrIrAccountSet.SourceConfig), (set.AccountingStandard, set.ClearingAccountCode, set.AccruedAccountCode, set.Source));
    }

    [Fact]
    public async Task ResolveAsync_ASwissCompanyUsesTheSwissStandard()
    {
        var tenant = _harness.UseTenantRecord("CHF");

        var set = await _harness.Service<GrIrAccountMappingResolver>().ResolveAsync(tenant.Id, CancellationToken.None);

        Assert.Equal(("swiss_or", "2300", GrIrAccountSet.SourceConfig), (set.AccountingStandard, set.AccruedAccountCode, set.Source));
    }

    [Fact]
    public async Task ResolveAsync_TheMappingOfTheCompanyWinsOverTheDefaultRow()
    {
        var tenant = _harness.UseTenantRecord("CHF");
        _harness.Repository<GrIrAccountMapping>().Items.Add(Mapping(null, "swiss_or", "9000"));
        _harness.Repository<GrIrAccountMapping>().Items.Add(Mapping(tenant.Id, "swiss_or", "9100"));

        var set = await _harness.Service<GrIrAccountMappingResolver>().ResolveAsync(tenant.Id, CancellationToken.None);

        Assert.Equal(("9100", GrIrAccountSet.SourceTenant), (set.AccruedAccountCode, set.Source));
    }

    [Fact]
    public async Task ResolveAsync_TheDefaultRowIsUsedWhenTheCompanyHasNone()
    {
        var tenant = _harness.UseTenantRecord("CHF");
        _harness.Repository<GrIrAccountMapping>().Items.Add(Mapping(null, "swiss_or", "9000"));

        var set = await _harness.Service<GrIrAccountMappingResolver>().ResolveAsync(tenant.Id, CancellationToken.None);

        Assert.Equal(("9000", GrIrAccountSet.SourceDefault), (set.AccruedAccountCode, set.Source));
    }

    [Fact]
    public async Task ResolveAsync_IgnoresInactiveRowsRowsOfAnotherStandardAndOfAnotherTenant()
    {
        var tenant = _harness.UseTenantRecord("CHF");
        var inactive = Mapping(tenant.Id, "swiss_or", "9100");
        inactive.SetActive(false);
        _harness.Repository<GrIrAccountMapping>().Items.Add(inactive);
        _harness.Repository<GrIrAccountMapping>().Items.Add(Mapping(tenant.Id, "oic", "9200"));
        _harness.Repository<GrIrAccountMapping>().Items.Add(Mapping(Guid.NewGuid(), "swiss_or", "9300"));

        var set = await _harness.Service<GrIrAccountMappingResolver>().ResolveAsync(tenant.Id, CancellationToken.None);

        Assert.Equal(("2300", GrIrAccountSet.SourceConfig), (set.AccruedAccountCode, set.Source));
    }

    [Fact]
    public async Task CurrencyAsync_IsTheDefaultCurrencyOfTheTenantOrEuro()
    {
        var resolver = _harness.Service<GrIrAccountMappingResolver>();
        var tenant = _harness.UseTenantRecord("CHF");

        Assert.Equal("CHF", await resolver.CurrencyAsync(tenant.Id, CancellationToken.None));
        Assert.Equal("EUR", await resolver.CurrencyAsync(Guid.NewGuid(), CancellationToken.None));
    }

    private static GrIrAccountMapping Mapping(Guid? tenant, string standard, string accrued)
    {
        var mapping = new GrIrAccountMapping(standard, "2010", "Clearing", accrued, "Accrued " + accrued);
        mapping.AssignTenant(tenant);
        return mapping;
    }
}
