// <copyright file="AnalyticsDssTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The data of the executive decision support tests.</summary>
internal static class AnalyticsDssTestSupport
{
    /// <summary>The statutory ledger of 2026 with one issued invoice, its product line and a euro rate.</summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The client of the owner and the customer.</returns>
    public static async Task<(HttpClient Client, Guid Customer)> SeedDssWorldAsync(this ApiFactory factory, string label)
    {
        var (client, years) = await factory.SeedStatutoryWorldAsync(label);
        var tenant = await factory.InGlobalScopeAsync(context => Task.FromResult(context.Set<FiscalYear>().IgnoreQueryFilters().Single(y => y.Id == years["FY2026"]).TenantId ?? Guid.Empty));
        var customer = await factory.AddContactAsync(tenant, "Rossi SA");
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var rate = new ExchangeRate("EUR", "CHF", new DateOnly(2025, 1, 1), 1m);
            rate.AssignTenant(tenant);
            _ = context.Add(rate);
            var product = new CatalogProduct("DSS-" + Guid.NewGuid().ToString("N")[..8], "Widget");
            product.AssignTenant(tenant);
            product.SetPricing(costPrice: 2m, 10m, 0m);
            _ = context.Add(product);
            var invoice = new Invoice(customer, "DSS-1", InvoiceTypes.Standard, new DateOnly(2026, 2, 1), "CHF");
            invoice.AssignTenant(tenant);
            invoice.SetTotals(1000m, 0m, 1000m, 0m, 1000m);
            invoice.SetDueDate(new DateOnly(2026, 3, 1));
            invoice.Issue(DateTime.UtcNow, null);
            _ = context.Add(invoice);
            var item = new InvoiceItem(invoice.Id, "Widget", 100m, 10m, 0m);
            item.AssignTenant(tenant);
            item.SetProduct(product.Id);
            item.SetAmounts(0m, 1000m);
            _ = context.Add(item);
            return await context.SaveChangesAsync();
        });
        return (client, customer);
    }
}
