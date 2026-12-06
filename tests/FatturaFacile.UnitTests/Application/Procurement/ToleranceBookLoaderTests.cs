// <copyright file="ToleranceBookLoaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ToleranceBookLoaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Load_WithoutRulesResolvesTheToleranceOfTheSettings()
    {
        var settings = _harness.Service<ProcurementSettingsService>();
        var price = await settings.PriceToleranceAsync(null, CancellationToken.None);
        var company = await settings.ForTenantAsync(CancellationToken.None);

        var book = await Loader().LoadAsync(null, CancellationToken.None);

        var tolerance = book.Resolve(null, InvoiceMatchTypes.ThreeWay, "EUR");
        Assert.Equal((price.Percent, price.Amount, company.OverReceiptTolerancePercent, 0m), (tolerance.PricePercent, tolerance.PriceAmount, tolerance.QuantityPercent, tolerance.QuantityAmount));
        Assert.Null(tolerance.RuleId);
    }

    [Fact]
    public async Task Load_ActiveRulesOverrideTheSettingsAndInactiveOnesAreIgnored()
    {
        var supplier = _harness.AddSupplier("A", "Alpha");
        AddRule(ToleranceScopes.Tenant, null, 7m, active: true);
        AddRule(ToleranceScopes.Supplier, supplier.Id, 9m, active: true);
        AddRule(ToleranceScopes.Supplier, supplier.Id, 50m, active: false);

        var forSupplier = await Loader().LoadAsync(supplier.Id, CancellationToken.None);
        var forOthers = await Loader().LoadAsync(Guid.NewGuid(), CancellationToken.None);
        var general = await Loader().LoadAsync(null, CancellationToken.None);

        Assert.Equal(9m, forSupplier.Resolve(null, InvoiceMatchTypes.ThreeWay, null).PricePercent);
        Assert.Equal(7m, forOthers.Resolve(null, InvoiceMatchTypes.ThreeWay, null).PricePercent);
        Assert.Equal(7m, general.Resolve(null, InvoiceMatchTypes.ThreeWay, null).PricePercent);
    }

    private void AddRule(string scope, Guid? supplier, decimal percent, bool active)
    {
        var rule = new InvoiceMatchToleranceRule(new ToleranceRuleSettings("Rule", scope, supplier, null, null, 100, percent, 0m, 0m, 0m, null, active, null));
        rule.AssignTenant(_harness.Tenant);
        _harness.Repository<InvoiceMatchToleranceRule>().Items.Add(rule);
    }

    private ToleranceBookLoader Loader() => _harness.Service<ToleranceBookLoader>();
}
