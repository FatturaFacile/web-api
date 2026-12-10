// <copyright file="PricingGuardrailTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the sales quotes and orders the margin guardrail judges.
/// </summary>
public static class PricingGuardrailTestSupport
{
    /// <summary>
    /// Adds a quote with one product line.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenant">The owning tenant.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="product">The product of the line.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="cost">The cost recorded on the line, zero to use the product cost.</param>
    /// <returns>The quote identifier.</returns>
    public static Task<Guid> AddQuoteAsync(this ApiFactory factory, Guid tenant, Guid customer, Guid product, decimal unitPrice, decimal cost = 0m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var quote = new Quote(customer, "QT-" + Guid.NewGuid().ToString("N")[..8], new DateOnly(2026, 6, 15), "EUR");
            quote.StartGroup();
            quote.AssignTenant(tenant);
            var line = new QuoteItem(quote.Id, "Line", 1m, unitPrice, 22m);
            line.AssignTenant(tenant);
            line.SetProduct(product);
            line.SetAmounts(0m, unitPrice);
            line.SetCosts(cost, 0m);
            _ = ctx.Quotes.Add(quote);
            _ = ctx.QuoteItems.Add(line);
            _ = await ctx.SaveChangesAsync();
            return quote.Id;
        });
    }

    /// <summary>
    /// Adds an order with one product line.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenant">The owning tenant.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="product">The product of the line.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <returns>The order identifier.</returns>
    public static Task<Guid> AddOrderAsync(this ApiFactory factory, Guid tenant, Guid customer, Guid product, decimal unitPrice)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], new DateOnly(2026, 6, 15), "EUR");
            order.AssignTenant(tenant);
            var line = new SalesOrderItem(order.Id, "Line", 1m, unitPrice, 22m);
            line.AssignTenant(tenant);
            line.SetProduct(product);
            line.SetAmounts(0m, unitPrice);
            _ = ctx.SalesOrders.Add(order);
            _ = ctx.SalesOrderItems.Add(line);
            _ = await ctx.SaveChangesAsync();
            return order.Id;
        });
    }
}
