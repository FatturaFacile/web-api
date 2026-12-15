// <copyright file="SalesOrdersTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the sales order HTTP tests.
/// </summary>
public static class SalesOrdersTestSupport
{
    public const string Root = "/api/v1/sales/orders";

    public const string LinesRoot = "/api/v1/sales/order-lines";

    public static object Body(Guid contact, string date = "2026-03-01", string description = "Widget", decimal quantity = 2m, decimal unitPrice = 50m, string? status = null)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["contact_id"] = contact,
            ["date"] = date,
            ["currency"] = "EUR",
            ["due_date"] = DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture).AddDays(31).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["notes"] = "Thanks",
            ["incoterm"] = "DAP",
            ["incoterm_place"] = "Zurich",
            ["items"] = new[] { new { description, quantity, unit_price = unitPrice, tax_rate = 22m } },
        };
        if (status is not null)
        {
            body["status"] = status;
        }

        return body;
    }

    public static Task<JsonElement> CreateOrderAsync(this HttpClient client, Guid contact, string date = "2026-03-01", string description = "Widget", string? status = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateOrderCoreAsync(client, Body(contact, date, description, status: status));
    }

    public static Task<JsonElement> CreateQuoteForConversionAsync(this HttpClient client, Guid contact, string date = "2026-03-01", string? validUntil = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateQuoteCoreAsync(client, contact, date, validUntil);
    }

    public static Task<JsonElement> PatchOrderAsync(this HttpClient client, string id, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PatchOrderCoreAsync(client, id, body);
    }

    private static async Task<JsonElement> CreateOrderCoreAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root, body);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CreateQuoteCoreAsync(HttpClient client, Guid contact, string date, string? validUntil)
    {
        var body = new
        {
            contact_id = contact,
            date,
            currency = "EUR",
            valid_until = validUntil,
            payment_terms_note = "ignored",
            items = new[]
            {
                new { description = "Widget", quantity = 2m, unit_price = 50m, tax_rate = 22m, cost_price = 30m },
                new { description = "Gadget", quantity = 1m, unit_price = 100m, tax_rate = 10m, cost_price = 0m },
            },
        };
        using var response = await client.PostAsJsonAsync("/api/v1/sales/quotes", body);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> PatchOrderCoreAsync(HttpClient client, string id, object body)
    {
        using var response = await client.PatchAsJsonAsync($"{Root}/{id}", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
