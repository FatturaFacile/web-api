// <copyright file="ItalianVatPlafondTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.IntegrationTests.Support;

public static class ItalianVatPlafondTestSupport
{
    public const string PlafondRoot = "/api/v1/italian-vat/plafond";

    public const string ReceiptsRoot = "/api/v1/italian-vat/receipts";

    public const string MovementsRoot = "/api/v1/italian-vat/goods-movements";

    public const string BalancesRoot = "/api/v1/italian-vat/goods-balances";

    public static Task<Guid> AddItalianContactAsync(this ApiFactory factory, Guid tenant) =>
        factory.AddContactAsync(tenant, "Export Srl", ContactTypes.Customer, "IT");

    public static Task<JsonElement> CreateDeclarationAsync(this HttpClient client, Guid contact) =>
        client.CreateAsync("/api/v1/invoicing/declarations-of-intent", new
        {
            contact_id = contact,
            direction = "received",
            protocol_number = "12345678901234567-000001",
            receipt_date = "2026-01-05",
            year = 2026,
            plafond_amount = 1000,
            valid_from = "2026-01-01",
            valid_to = "2026-12-31",
        });

    public static object VentilationBody() => new
    {
        entry_date = "2025-02-10",
        gross_takings = 1000,
        purchase_basis = new object[] { new { rate = 22, amount = 600 }, new { rate = 10, amount = 300 }, new { rate = 0, amount = 100, nature = "N4" } },
    };

    public static object MovementBody(Guid contact, string type = "received", decimal quantity = 5m) => new
    {
        movement_date = "2025-02-10",
        movement_type = type,
        contact_id = contact,
        description = "Bolts",
        quantity,
        value = 10,
    };

    public static Task<HttpResponseMessage> PostWithKeyAsync(HttpClient client, string path, object body, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostWithKeyCoreAsync(client, path, body, key);
    }

    private static async Task<HttpResponseMessage> PostWithKeyCoreAsync(HttpClient client, string path, object body, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }
}
