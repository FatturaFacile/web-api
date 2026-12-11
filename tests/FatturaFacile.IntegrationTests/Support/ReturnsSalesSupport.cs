// <copyright file="ReturnsSalesSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Sales;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the sales the customer return tests send back.
/// </summary>
public static class ReturnsSalesSupport
{
    /// <summary>
    /// Sells three routers at 100 with a 10% discount and 22% VAT, through the invoicing API.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="world">The world.</param>
    /// <param name="daysAgo">How many days ago the invoice is dated.</param>
    /// <param name="date">An exact date, instead of the days ago.</param>
    /// <returns>The invoice and its line.</returns>
    public static Task<ReturnSale> SellAsync(this HttpClient client, ReturnsWorld world, int daysAgo, string? date = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(world);
        return SellCoreAsync(client, world, daysAgo, date);
    }

    /// <summary>
    /// Seeds a delivery note of the customer with one priced line of the product.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="customer">The customer of the delivery note.</param>
    /// <param name="daysAgo">How many days ago the delivery note is dated.</param>
    /// <returns>The delivery note and its line.</returns>
    public static Task<(Guid Note, Guid Item)> AddDeliveryNoteAsync(this ApiFactory factory, ReturnsWorld world, Guid customer, int daysAgo)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var note = new DeliveryNote(customer, "DDT-" + Guid.NewGuid().ToString("N")[..8], Today.AddDays(-daysAgo));
            note.AssignTenant(world.Tenant);
            var item = new DeliveryNoteItem(note.Id, "Delivered router", 5m, 40m, 22m);
            item.AssignTenant(world.Tenant);
            item.SetReferences(null, world.Product);
            _ = ctx.Set<DeliveryNote>().Add(note);
            _ = ctx.Set<DeliveryNoteItem>().Add(item);
            _ = await ctx.SaveChangesAsync();
            return (note.Id, item.Id);
        });
    }

    /// <summary>
    /// Seeds a Swiss invoice of the customer, for the fiscal check of its credit note.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <returns>The invoice.</returns>
    public static Task<Guid> AddSwissInvoiceAsync(this ApiFactory factory, ReturnsWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(world.Customer, "INV-CH-" + Guid.NewGuid().ToString("N")[..8], InvoiceTypes.Standard, Today.AddDays(-3), "CHF");
            invoice.AssignTenant(world.Tenant);
            invoice.SetFiscalFlags(Invoice.JurisdictionSwitzerland, splitPayment: false, reverseCharge: false);
            _ = ctx.Set<Invoice>().Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>
    /// Requests the return of two of the three routers sold.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="world">The world.</param>
    /// <param name="sale">The sale.</param>
    /// <param name="reason">The reason code.</param>
    /// <param name="extra">Fields added to the body.</param>
    /// <returns>The customer return.</returns>
    public static Task<JsonElement> RequestReturnAsync(this HttpClient client, ReturnsWorld world, ReturnSale sale, string reason = "changed_mind", IReadOnlyDictionary<string, object?>? extra = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(sale);
        return RequestCoreAsync(client, world, sale, reason, extra);
    }

    private static async Task<ReturnSale> SellCoreAsync(HttpClient client, ReturnsWorld world, int daysAgo, string? date)
    {
        var invoice = await client.CreateInvoiceAsync(new
        {
            contact_id = world.Customer,
            invoice_type = "standard",
            date = date ?? Day(Today.AddDays(-daysAgo)),
            currency = "EUR",
            exchange_rate = 1m,
            jurisdiction = "IT",
            items = new[] { new { product_id = world.Product, description = "Returned router", quantity = 3m, unit_price = 100m, tax_rate = 22m, discount_percentage = 10m } },
        });
        return new ReturnSale(invoice.Id(), invoice.GetProperty("items")[0].Id());
    }

    private static async Task<JsonElement> RequestCoreAsync(HttpClient client, ReturnsWorld world, ReturnSale sale, string reason, IReadOnlyDictionary<string, object?>? extra)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["contact_id"] = world.Customer,
            ["invoice_id"] = sale.Invoice,
            ["reason_code"] = reason,
            ["lines"] = new[] { new { invoice_item_id = sale.Item, quantity = 2m } },
        };
        foreach (var pair in extra ?? new Dictionary<string, object?>(StringComparer.Ordinal))
        {
            body[pair.Key] = pair.Value;
        }

        using var response = await client.PostAsJsonAsync(Root + "/customer-returns", body);
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
