// <copyright file="RebatesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the rebate accrual, run and settlement tests.
/// </summary>
public static class RebatesTestSupport
{
    /// <summary>The agreements route.</summary>
    public const string Agreements = "/api/v1/rebates/agreements";

    /// <summary>Gets today in UTC, which is close enough to the calendar of a test company for the dates of a test.</summary>
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>Formats a date as the API reads it.</summary>
    /// <param name="date">The date.</param>
    /// <returns>The date as "yyyy-MM-dd".</returns>
    public static string Day(this DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Creates and activates an agreement.</summary>
    /// <param name="client">The client of an owner of the company.</param>
    /// <param name="code">The code.</param>
    /// <param name="contact">The customer or supplier.</param>
    /// <param name="direction">"sales" or "purchase".</param>
    /// <param name="startsOn">The first day.</param>
    /// <param name="endsOn">The last day.</param>
    /// <param name="extra">Fields that complete or replace the default ones.</param>
    /// <returns>The agreement.</returns>
    public static Task<Guid> CreateActiveAgreementAsync(this HttpClient client, string code, Guid contact, string direction, DateOnly startsOn, DateOnly endsOn, IDictionary<string, object?>? extra = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateActiveAgreementCoreAsync(client, code, contact, direction, startsOn, endsOn, extra);
    }

    /// <summary>Reads a decimal property of an object.</summary>
    /// <param name="data">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value.</returns>
    public static decimal Money(this JsonElement data, string name) => data.GetProperty(name).GetDecimal();

    private static async Task<Guid> CreateActiveAgreementCoreAsync(HttpClient client, string code, Guid contact, string direction, DateOnly startsOn, DateOnly endsOn, IDictionary<string, object?>? extra)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["code"] = code,
            ["name"] = "Agreement " + code,
            ["direction"] = direction,
            ["contact_id"] = contact,
            ["starts_on"] = startsOn.Day(),
            ["ends_on"] = endsOn.Day(),
            ["tiers"] = new object[] { new { threshold_amount = 0, rate_percent = 1 }, new { threshold_amount = 10000, rate_percent = 2 } },
        };
        foreach (var (key, value) in extra ?? new Dictionary<string, object?>(StringComparer.Ordinal))
        {
            body[key] = value;
        }

        using var created = await client.PostAsJsonAsync(Agreements, body);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = Guid.Parse((await created.ReportDataAsync()).GetProperty("id").GetString()!);
        using var planned = await PlanAsync(client, id, extra);
        using var activated = await client.PostAsJsonAsync($"{Agreements}/{id}/activate", new { });
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        return id;
    }

    private static async Task<HttpResponseMessage> PlanAsync(HttpClient client, Guid agreement, IDictionary<string, object?>? extra)
    {
        if (extra is null || !extra.TryGetValue("contribution", out var contribution) || contribution is null)
        {
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        var response = await client.PostAsJsonAsync($"{Agreements}/{agreement}/contributions", contribution);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return response;
    }
}
