// <copyright file="CreditCollectionTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the collection case, promise and dispute integration tests.</summary>
public static class CreditCollectionTestSupport
{
    public const string Root = "/api/v1/credit-management";

    public const string Cases = Root + "/cases";

    public const string Promises = Root + "/promises";

    public const string Disputes = Root + "/disputes";

    public const string Strategies = Root + "/dunning-strategies";

    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>Gets the text of a day relative to today.</summary>
    /// <param name="offset">The days from today.</param>
    /// <returns>The day as "yyyy-MM-dd".</returns>
    public static string Day(int offset) => Today.AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Gets the number of the nth case of the year.</summary>
    /// <param name="sequence">The position of the case in the year, from 1.</param>
    /// <returns>The case number, "CC-2027-0001" for the first.</returns>
    public static string CaseNumber(int sequence) => "CC-" + Today.Year.ToString(CultureInfo.InvariantCulture) + "-" + sequence.ToString("0000", CultureInfo.InvariantCulture);

    public static string Str(this JsonElement row, string name) => row.GetProperty(name).GetString()!;

    public static decimal Num(this JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    public static bool IsNil(this JsonElement row, string name) => row.GetProperty(name).ValueKind == JsonValueKind.Null;

    /// <summary>Creates a dunning strategy of three steps: a reminder after 7 days, a call with a fee after 30 and an escalation after 90.</summary>
    /// <param name="client">The client.</param>
    /// <param name="name">The name.</param>
    /// <param name="isDefault">Whether the strategy is the default one.</param>
    /// <param name="active">Whether the strategy can be given to new cases.</param>
    /// <returns>The strategy.</returns>
    public static async Task<JsonElement> CreateStrategyAsync(this HttpClient client, string name = "Standard", bool isDefault = true, bool active = true)
    {
        var steps = new object[]
        {
            new { name = "First reminder", days_after_due = 7, channel = "email" },
            new { name = "Phone call", days_after_due = 30, channel = "phone", fee_amount = 10m },
            new { name = "Final notice", days_after_due = 90, channel = "registered_letter", escalates = true },
        };
        using var response = await client.PostAsJsonAsync(Strategies, new { name, is_default = isDefault, is_active = active, steps });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    /// <summary>Opens a collection case and returns it.</summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The case.</returns>
    public static async Task<JsonElement> OpenCaseAsync(this HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Cases, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    /// <summary>Reads a case.</summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The case.</param>
    /// <returns>The case with everything it holds.</returns>
    public static async Task<JsonElement> ReadCaseAsync(this HttpClient client, string id)
    {
        using var response = await client.GetAtAsync($"{Cases}/{id}");
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
