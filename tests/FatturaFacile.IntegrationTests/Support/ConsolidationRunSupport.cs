// <copyright file="ConsolidationRunSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the consolidation run, dividend and transaction tests.
/// </summary>
internal static class ConsolidationRunSupport
{
    /// <summary>
    /// The consolidation runs route.
    /// </summary>
    public const string RunsRoot = ConsolidationRoot + "/runs";

    /// <summary>
    /// The intragroup dividends route.
    /// </summary>
    public const string DividendsRoot = ConsolidationRoot + "/intragroup-dividends";

    /// <summary>
    /// The intragroup transactions route.
    /// </summary>
    public const string TransactionsRoot = ConsolidationRoot + "/intragroup-transactions";

    /// <summary>
    /// Gets the path of a sub-resource of a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="suffix">The suffix, starting with a slash.</param>
    /// <returns>The path.</returns>
    public static string GroupPath(string group, string suffix) => $"{ConsolidationGroupsRoot}/{group}{suffix}";

    /// <summary>
    /// Makes both tenants of a world account in euro, the currency of the test groups, so a run needs no exchange rate.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <returns>A task that completes when both tenants are saved.</returns>
    public static async Task UseEuroAccountingAsync(this ApiFactory factory, LedgerWorld world)
    {
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        await factory.UseAccountingCurrencyAsync(world.Foreign, "EUR");
    }

    /// <summary>
    /// Runs the consolidation of a group through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="group">The group.</param>
    /// <param name="period">The fiscal period.</param>
    /// <returns>The run.</returns>
    public static async Task<JsonElement> CreateRunAsync(this HttpClient client, string group, string period)
    {
        using var response = await client.PostAsJsonAsync(GroupPath(group, "/runs"), new { fiscal_period_id = period });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Clone();
    }

    /// <summary>
    /// Adds an intragroup dividend through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="group">The group.</param>
    /// <param name="payer">The member that pays.</param>
    /// <param name="receiver">The member that receives.</param>
    /// <returns>The dividend.</returns>
    public static async Task<JsonElement> AddDividendAsync(this HttpClient client, string group, Guid payer, Guid receiver)
    {
        using var response = await client.PostAsJsonAsync(GroupPath(group, "/intragroup-dividends"), DividendBody(payer, receiver));
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Clone();
    }

    /// <summary>
    /// Adds an intragroup transaction through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="group">The group.</param>
    /// <param name="seller">The member that sells.</param>
    /// <param name="buyer">The member that buys.</param>
    /// <returns>The transaction.</returns>
    public static async Task<JsonElement> AddTransactionAsync(this HttpClient client, string group, Guid seller, Guid buyer)
    {
        using var response = await client.PostAsJsonAsync(GroupPath(group, "/intragroup-transactions"), TransactionBody(seller, buyer));
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Clone();
    }

    /// <summary>
    /// Builds a valid dividend body.
    /// </summary>
    /// <param name="payer">The member that pays.</param>
    /// <param name="receiver">The member that receives.</param>
    /// <returns>The body.</returns>
    public static object DividendBody(Guid payer, Guid receiver) => new
    {
        payer_tenant_id = payer,
        receiver_tenant_id = receiver,
        dividend_date = "2026-01-15",
        amount = 100,
        income_account_id = Guid.NewGuid(),
        equity_account_id = Guid.NewGuid(),
    };

    /// <summary>
    /// Builds a valid transaction body.
    /// </summary>
    /// <param name="seller">The member that sells.</param>
    /// <param name="buyer">The member that buys.</param>
    /// <returns>The body.</returns>
    public static object TransactionBody(Guid seller, Guid buyer) => new
    {
        seller_tenant_id = seller,
        buyer_tenant_id = buyer,
        asset_type = "inventory",
        transaction_date = "2026-01-10",
        sale_price = 150,
        seller_cost = 100,
        asset_account_id = Guid.NewGuid(),
        profit_account_id = Guid.NewGuid(),
    };

    /// <summary>
    /// Sorts the names of the fields.
    /// </summary>
    /// <param name="names">The names.</param>
    /// <returns>The names in ordinal order.</returns>
    public static string[] Keys(params string[] names) => [.. names.Order(StringComparer.Ordinal)];

    /// <summary>
    /// Reads the sorted names of the fields of a 422 response.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <returns>The names.</returns>
    public static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response)
        => [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    /// <summary>
    /// Sends a request with an empty JSON body.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="method">The method.</param>
    /// <param name="path">The path.</param>
    /// <returns>The response.</returns>
    public static async Task<HttpResponseMessage> SendEmptyAsync(HttpClient client, HttpMethod method, string path)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(new { }) };
        return await client.SendAsync(request);
    }
}
