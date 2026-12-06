// <copyright file="BlanketAgreementsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the blanket agreements integration tests.
/// </summary>
public static class BlanketAgreementsTestSupport
{
    public const string Root = "/api/v1/blanket-agreements";

    /// <summary>
    /// Formats a date relative to today (the call-off rules compare the validity with the current day).
    /// </summary>
    /// <param name="offsetDays">The number of days from today.</param>
    /// <returns>The date as "yyyy-MM-dd".</returns>
    public static string DateText(int offsetDays) =>
        DateOnly.FromDateTime(DateTime.UtcNow).AddDays(offsetDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static object Line(string description, decimal quantity, decimal unitPrice, decimal discount = 0m) => new
    {
        description,
        unit_of_measure = "PCS",
        target_quantity = quantity,
        unit_price = unitPrice,
        discount_percent = discount,
        tax_rate = 22m,
        delivery_schedule = new[] { new { date = DateText(30), quantity = 10 } },
    };

    public static object ValueLine(string description, decimal amount, decimal unitPrice) => new
    {
        description,
        target_quantity = amount / unitPrice,
        unit_price = unitPrice,
        tax_rate = 22m,
        target_amount = amount,
    };

    /// <summary>
    /// Builds a quantity based agreement of two lines: "Widget" (100 at 10) and "Gadget" (50 at 20 with 10% off), worth 1900.
    /// </summary>
    /// <param name="contact">The customer.</param>
    /// <param name="validFromOffset">The first day of validity, in days from today.</param>
    /// <param name="validToOffset">The last day of validity, in days from today.</param>
    /// <param name="tolerance">The over release tolerance percent.</param>
    /// <returns>The request body.</returns>
    public static object Body(Guid contact, int validFromOffset = -30, int validToOffset = 300, decimal tolerance = 0m) => new
    {
        contact_id = contact,
        agreement_type = "quantity_based",
        valid_from = DateText(validFromOffset),
        valid_to = DateText(validToOffset),
        currency_code = "EUR",
        exchange_rate = 1m,
        pricing_lock_mode = "fixed_contract_price",
        over_release_tolerance_percent = tolerance,
        payment_terms = "30 days",
        incoterms = "DAP",
        notes = "Frame contract",
        lines = new[] { Line("Widget", 100m, 10m), Line("Gadget", 50m, 20m, 10m) },
    };

    /// <summary>
    /// Builds a value based agreement with one line stating its own amount.
    /// </summary>
    /// <param name="contact">The customer.</param>
    /// <param name="committed">The committed amount of the agreement.</param>
    /// <param name="lineAmount">The amount of the only line.</param>
    /// <returns>The request body.</returns>
    public static object ValueBody(Guid contact, decimal committed = 5000m, decimal lineAmount = 1000m) => new
    {
        contact_id = contact,
        agreement_type = "value_based",
        valid_from = DateText(-30),
        valid_to = DateText(300),
        total_committed_amount = committed,
        lines = new[] { ValueLine("Retainer", lineAmount, 10m) },
    };

    public static object Release(string line, decimal? quantity = null, decimal? amount = null) => new
    {
        blanket_agreement_line_id = line,
        quantity,
        amount,
    };

    public static object CallOffBody(params object[] lines) => new { lines };

    public static string[] LineIds(this JsonElement agreement) =>
        [.. agreement.GetProperty("lines").EnumerateArray().Select(line => line.Id())];

    public static Task<HttpResponseMessage> PostActionAsync(this HttpClient client, string path, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(path, body ?? new { });
    }

    public static Task<JsonElement> GetAgreementAsync(this HttpClient client, string id)
    {
        ArgumentNullException.ThrowIfNull(client);
        return GetAgreementCoreAsync(client, id);
    }

    public static Task<JsonElement> CreateActiveAgreementAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateActiveAgreementCoreAsync(client, body);
    }

    public static Task<JsonElement> CallOffAgreementAsync(this HttpClient client, string id, params object[] releases)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CallOffAgreementCoreAsync(client, id, releases);
    }

    private static async Task<JsonElement> GetAgreementCoreAsync(HttpClient client, string id)
    {
        using var response = await client.GetAtAsync($"{Root}/{id}");
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CreateActiveAgreementCoreAsync(HttpClient client, object body)
    {
        var created = await client.CreateAsync(Root, body);
        using var response = await client.PostActionAsync($"{Root}/{created.Id()}/activate");
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CallOffAgreementCoreAsync(HttpClient client, string id, object[] releases)
    {
        using var response = await client.PostActionAsync($"{Root}/{id}/call-off", CallOffBody(releases));
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
