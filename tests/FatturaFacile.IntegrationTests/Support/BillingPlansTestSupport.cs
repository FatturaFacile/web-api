// <copyright file="BillingPlansTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the billing plans integration tests.
/// </summary>
public static class BillingPlansTestSupport
{
    /// <summary>
    /// The collection route of the billing plans.
    /// </summary>
    public const string Root = "/api/v1/invoicing/billing-plans";

    /// <summary>
    /// Formats a date relative to today (the run compares the target dates with the current day).
    /// </summary>
    /// <param name="offsetDays">The number of days from today.</param>
    /// <returns>The date as "yyyy-MM-dd".</returns>
    public static string DateText(int offsetDays) => BlanketAgreementsTestSupport.DateText(offsetDays);

    /// <summary>
    /// Builds a plan item stating a percentage of the net total of the order.
    /// </summary>
    /// <param name="name">The milestone name.</param>
    /// <param name="percentage">The percentage of the net total.</param>
    /// <param name="dayOffset">The target date, in days from today.</param>
    /// <returns>The request item.</returns>
    public static object Percent(string name, decimal percentage, int dayOffset) => new
    {
        name,
        percentage,
        target_date = DateText(dayOffset),
    };

    /// <summary>
    /// Builds a plan item stating a net amount.
    /// </summary>
    /// <param name="name">The milestone name.</param>
    /// <param name="amount">The net amount.</param>
    /// <param name="dayOffset">The target date, in days from today.</param>
    /// <returns>The request item.</returns>
    public static object Fixed(string name, decimal amount, int dayOffset) => new
    {
        name,
        amount,
        target_date = DateText(dayOffset),
    };

    /// <summary>
    /// Builds the body that creates a plan.
    /// </summary>
    /// <param name="order">The sales order.</param>
    /// <param name="items">The plan items.</param>
    /// <returns>The request body.</returns>
    public static object Body(string order, params object[] items) => new
    {
        sales_order_id = order,
        items,
    };

    /// <summary>
    /// Gets the ids of the items of a plan, in the order of its target dates.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <returns>The item ids.</returns>
    public static string[] ItemIds(this JsonElement plan) =>
        [.. plan.GetProperty("items").EnumerateArray().Select(item => item.Id())];

    /// <summary>
    /// Creates a plan and expects it to be created.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="order">The sales order id.</param>
    /// <param name="items">The plan items.</param>
    /// <returns>The created plan.</returns>
    public static Task<JsonElement> CreatePlanAsync(this HttpClient client, string order, params object[] items)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreatePlanCoreAsync(client, order, items);
    }

    /// <summary>
    /// Reads a plan and expects it to exist.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="id">The plan id.</param>
    /// <returns>The plan.</returns>
    public static Task<JsonElement> GetPlanAsync(this HttpClient client, string id)
    {
        ArgumentNullException.ThrowIfNull(client);
        return GetPlanCoreAsync(client, id);
    }

    /// <summary>
    /// Invoices an item of a plan, with the given overrides or without a body at all.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="plan">The plan id.</param>
    /// <param name="item">The item id.</param>
    /// <param name="body">The overrides, or <see langword="null"/> to send no body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> InvoiceItemAsync(this HttpClient client, string plan, string item, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        var path = $"{Root}/{plan}/items/{item}/invoice";
        return body is null ? client.PostAsync(new Uri(path, UriKind.Relative), content: null) : client.PostAsJsonAsync(path, body);
    }

    /// <summary>
    /// Invoices every pending item due up to a date.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="upToOffset">The limit date, in days from today.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> RunAsync(this HttpClient client, int upToOffset)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Root}/run", new { up_to_date = DateText(upToOffset) });
    }

    /// <summary>
    /// Cancels a plan.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="plan">The plan id.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> CancelPlanAsync(this HttpClient client, string plan)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Root}/{plan}/cancel", new { });
    }

    private static async Task<JsonElement> CreatePlanCoreAsync(HttpClient client, string order, object[] items)
    {
        using var response = await client.PostAsJsonAsync(Root, Body(order, items));
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> GetPlanCoreAsync(HttpClient client, string id)
    {
        using var response = await client.GetAtAsync($"{Root}/{id}");
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
