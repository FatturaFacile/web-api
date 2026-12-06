// <copyright file="DropshipVatContextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipVatContextTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task CustomerCountryAsync_ReadsTheCountryOfTheCustomerOfTheSalesOrder()
    {
        var sales = _harness.AddDropshipSalesOrder("DE");

        var country = await Context().CustomerCountryAsync(sales.Id, CancellationToken.None);

        Assert.Equal("DE", country);
    }

    [Fact]
    public async Task CustomerCountryAsync_WithoutASalesOrderIsEmpty()
    {
        Assert.Equal(string.Empty, await Context().CustomerCountryAsync(null, CancellationToken.None));
        Assert.Equal(string.Empty, await Context().CustomerCountryAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_DefaultsTheBuyerToItalyAndTakesTheSupplierCountryFromItsContact()
    {
        var order = _harness.AddFulfilmentOrder();

        var resolution = await Context().ResolveAsync(order, "FR", "FR", CancellationToken.None);

        Assert.Equal(("IT", "CH", "FR", "FR", DropshipVatSchemes.Import), (resolution.BuyerCountry, resolution.SupplierCountry, resolution.CustomerCountry, resolution.DeliveryCountry, resolution.Scheme));
    }

    [Fact]
    public async Task ResolveAsync_TakesTheBuyerFromTheCountryOfTheTenant()
    {
        _ = _harness.UseTenantRecord("CHF");
        var order = _harness.AddFulfilmentOrder();

        var resolution = await Context().ResolveAsync(order, "CH", "CH", CancellationToken.None);

        Assert.Equal(("CH", DropshipVatSchemes.Domestic), (resolution.BuyerCountry, resolution.Scheme));
    }

    [Fact]
    public async Task ResolveAsync_ASupplierWithoutAContactIsInTheCountryOfTheBuyer()
    {
        var order = _harness.AddFulfilmentOrder(configure: s => s.SetContact(null));

        var resolution = await Context().ResolveAsync(order, "IT", "IT", CancellationToken.None);

        Assert.Equal(("IT", "IT", DropshipVatSchemes.Domestic), (resolution.BuyerCountry, resolution.SupplierCountry, resolution.Scheme));
    }

    [Fact]
    public async Task ResolveAsync_AnUnknownSupplierIsInTheCountryOfTheBuyer()
    {
        var order = _harness.AddFulfilmentOrder();
        _harness.Repository<Supplier>().Items.Clear();

        var resolution = await Context().ResolveAsync(order, "IT", "IT", CancellationToken.None);

        Assert.Equal("IT", resolution.SupplierCountry);
    }

    [Fact]
    public async Task ResolveAsync_ACustomerWithoutACountryIsWhereTheGoodsGo()
    {
        var order = _harness.AddFulfilmentOrder();

        var resolution = await Context().ResolveAsync(order, " ", "DE", CancellationToken.None);

        Assert.Equal(("DE", false), (resolution.CustomerCountry, resolution.CustomerCountryMismatch));
    }

    [Fact]
    public async Task ResolveAsync_ARequestWithoutATenantStillResolves()
    {
        _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var order = _harness.AddFulfilmentOrder();

        var resolution = await Context().ResolveAsync(order, "IT", "IT", CancellationToken.None);

        Assert.Equal("IT", resolution.BuyerCountry);
    }

    [Fact]
    public async Task ResolveAsync_RefusesAMissingOrder() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Context().ResolveAsync(null!, "IT", "IT", CancellationToken.None));

    private DropshipVatContext Context() => _harness.Service<DropshipVatContext>();
}
