// <copyright file="PaymentRunsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the HTTP tests of the "accounts-payable/payment-runs" and "accounts-payable/supplier-terms" endpoints.
/// </summary>
public static class PaymentRunsTestSupport
{
    /// <summary>The root of the payment run endpoints.</summary>
    public const string Runs = "/api/v1/accounts-payable/payment-runs";

    /// <summary>The root of the supplier terms endpoints.</summary>
    public const string Terms = "/api/v1/accounts-payable/supplier-terms";

    /// <summary>
    /// Gets an execution date that is never before today in the calendar of the tenant.
    /// </summary>
    /// <returns>The date, as the client sends it.</returns>
    public static string ExecutionDate() => DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Builds the body of a preview or of a creation that selects every invoice due by 2030.
    /// </summary>
    /// <param name="itemIds">The invoices ticked, or <see langword="null"/> for every due invoice.</param>
    /// <param name="notes">The notes of the run.</param>
    /// <param name="bank">The ledger account of the bank the run pays from, if any.</param>
    /// <returns>The body.</returns>
    public static object Criteria(IEnumerable<string>? itemIds = null, string? notes = null, Guid? bank = null) => new
    {
        bank_account_id = bank,
        currency = "eur",
        cutoff_date = "2030-01-01",
        execution_date = ExecutionDate(),
        include_skonto = false,
        net_credit_notes = true,
        item_ids = itemIds?.ToArray(),
        notes,
    };

    /// <summary>
    /// Prepares a draft run with every invoice.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body; every due invoice when omitted.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> CreateRunAsync(this HttpClient client, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(Runs, body ?? Criteria());
    }

    /// <summary>
    /// Prepares a draft run with every invoice and returns it.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="bank">The ledger account of the bank the run pays from, if any.</param>
    /// <returns>The data of the run.</returns>
    public static Task<JsonElement> CreateRunDataAsync(this HttpClient client, Guid? bank = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateRunDataCoreAsync(client, bank);
    }

    /// <summary>
    /// Prepares a draft run with every invoice and returns its identifier.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="bank">The ledger account of the bank the run pays from, if any.</param>
    /// <returns>The identifier.</returns>
    public static async Task<string> CreateRunIdAsync(this HttpClient client, Guid? bank = null) =>
        (await client.CreateRunDataAsync(bank)).Id();

    /// <summary>
    /// Posts to an action of a run and returns the response.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The run.</param>
    /// <param name="action">The action: submit, recall, approve, execute...</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> RunActionAsync(this HttpClient client, string id, string action)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Runs}/{id}/{action}", new { });
    }

    /// <summary>
    /// Posts an empty body with a JSON content type, as a client that sends nothing to an action does.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The path.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostWithoutBodyAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostWithoutBodyCoreAsync(client, path);
    }

    /// <summary>
    /// Reads a run.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The run.</param>
    /// <returns>The data of the run.</returns>
    public static Task<JsonElement> ReadRunAsync(this HttpClient client, string id)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ReadRunCoreAsync(client, id);
    }

    /// <summary>
    /// Registers a cash-discount agreement of a supplier and returns its identifier.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="supplier">The supplier.</param>
    /// <returns>The identifier of the agreement.</returns>
    public static Task<string> CreateTermIdAsync(this HttpClient client, Guid supplier)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateTermIdCoreAsync(client, supplier);
    }

    private static async Task<JsonElement> ReadRunCoreAsync(HttpClient client, string id)
    {
        using var response = await client.GetAtAsync($"{Runs}/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<string> CreateTermIdCoreAsync(HttpClient client, Guid supplier)
    {
        using var response = await client.PostAsJsonAsync(Terms, new { supplier_id = supplier, skonto_percentage = 2, skonto_days = 10, net_days = 30 });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<HttpResponseMessage> PostWithoutBodyCoreAsync(HttpClient client, string path)
    {
        using var content = new StringContent(string.Empty, System.Text.Encoding.UTF8, "application/json");
        return await client.PostAsync(new Uri(path, UriKind.Relative), content);
    }

    private static async Task<JsonElement> CreateRunDataCoreAsync(HttpClient client, Guid? bank)
    {
        using var response = await client.CreateRunAsync(Criteria(bank: bank));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
