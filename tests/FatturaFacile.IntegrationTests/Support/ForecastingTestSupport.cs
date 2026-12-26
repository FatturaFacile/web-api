// <copyright file="ForecastingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Records the forecasting tests seed straight into the database.</summary>
public static class ForecastingTestSupport
{
    /// <summary>The root of the module.</summary>
    public const string Root = "/api/v1/forecasting";

    /// <summary>Seeds two invoices paid ten days late, two open ones (one overdue) and an open supplier bill due today.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The customer.</returns>
    public static async Task<Guid> SeedForecastingLedgerAsync(this ApiFactory factory, Guid tenantId)
    {
        var customer = await factory.AddContactAsync(tenantId, "Slow Payer SA");
        var supplier = await factory.AddContactAsync(tenantId, "Supplier SA", ContactTypes.Supplier);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            foreach (var (number, amount, dueIn, paid) in new[] { ("F-1", 100m, -100, true), ("F-2", 100m, -60, true), ("F-3", 1000m, -5, false), ("F-4", 2000m, 30, false) })
            {
                var invoice = new Invoice(customer, number, InvoiceTypes.Standard, today.AddDays(dueIn - 30), "CHF");
                invoice.AssignTenant(tenantId);
                invoice.SetTotals(amount, 0m, amount, 0m, amount);
                invoice.SetDueDate(today.AddDays(dueIn));
                invoice.Issue(DateTime.UtcNow, by: null);
                if (paid)
                {
                    invoice.ApplyCollected(amount);
                    var payment = new InvoicePayment(invoice.Id, amount, today.AddDays(dueIn + 10));
                    payment.AssignTenant(tenantId);
                    _ = ctx.Add(payment);
                }

                _ = ctx.Add(invoice);
            }

            var bill = new PassiveInvoice(supplier, "B-1", today);
            bill.SetKind("TD01", "CHF");
            bill.SetAmounts(500m, 500m, 0m, 0m, 0m, 0m);
            bill.AssignTenant(tenantId);
            _ = ctx.Add(bill);
            return await ctx.SaveChangesAsync();
        });
        return customer;
    }

    /// <summary>Seeds a product with ten units ordered in each of the last 24 months from the primary warehouse.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="withStockItem">Whether the product has a stock item.</param>
    /// <returns>The product and the warehouse.</returns>
    public static async Task<ForecastingDemandSeed> SeedForecastingDemandAsync(this ApiFactory factory, Guid tenantId, bool withStockItem = true)
    {
        var customer = await factory.AddContactAsync(tenantId, "Buyer SA");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var month = new DateOnly(today.Year, today.Month, 1);
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var warehouse = new Warehouse($"FW-{suffix}", "Main warehouse", isPrimary: true);
            warehouse.AssignTenant(tenantId);
            var product = new CatalogProduct($"FC-{suffix}", "Forecast widget");
            product.AssignTenant(tenantId);
            ctx.AddRange(warehouse, product);
            if (withStockItem)
            {
                var category = new StockItemCategory($"FC-{suffix}", "Goods");
                category.AssignTenant(tenantId);
                var item = new StockItem(category.Id, $"FC-{suffix}", "Forecast widget");
                item.AssignTenant(tenantId);
                item.Link(companyId: null, product.Id);
                ctx.AddRange(category, item);
            }

            for (var back = 1; back <= 24; back++)
            {
                var order = new SalesOrder(customer, string.Create(CultureInfo.InvariantCulture, $"FO-{suffix}-{back}"), month.AddMonths(-back), "CHF");
                order.AssignTenant(tenantId);
                order.ChangeStatus(SalesOrderStatus.Confirmed);
                var line = new SalesOrderItem(order.Id, "Widget", 10m, 5m, 8.1m);
                line.SetProduct(product.Id);
                line.AssignTenant(tenantId);
                ctx.AddRange(order, line);
            }

            _ = await ctx.SaveChangesAsync();
            return new ForecastingDemandSeed(product.Id, warehouse.Id);
        });
    }
}
