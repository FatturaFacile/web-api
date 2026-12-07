// <copyright file="VatPeriodTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the VAT period settlement HTTP tests.
/// </summary>
public static class VatPeriodTestSupport
{
    /// <summary>
    /// The route of the VAT period settlements.
    /// </summary>
    public const string VatPeriodSettlementsRoot = "/api/v1/vat/settlements";

    /// <summary>
    /// Locks a monthly period of 2026 through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="month">The month.</param>
    /// <returns>The locked period.</returns>
    public static Task<JsonElement> LockMonthAsync(this HttpClient client, int month)
    {
        ArgumentNullException.ThrowIfNull(client);
        return LockMonthCoreAsync(client, month);
    }

    private static async Task<JsonElement> LockMonthCoreAsync(HttpClient client, int month)
    {
        using var response = await client.PostAsJsonAsync(VatPeriodSettlementsRoot, new { period_type = "monthly", year = 2026, period = month });
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
