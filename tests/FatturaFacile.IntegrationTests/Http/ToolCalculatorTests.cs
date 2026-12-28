// <copyright file="ToolCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The stateless calculators of the "Tools" section over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ToolCalculatorTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Tools = "/api/v1/tools";

    /// <summary>Every member reads the VAT rates in force on the chosen day.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task VatRates_FollowTheDay()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsRates");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var current = await member.GetAtAsync($"{Tools}/vat-calculator/rates?on_date=2026-06-01");
        using var past = await member.GetAtAsync($"{Tools}/vat-calculator/rates?on_date=2023-06-01");
        using var today = await member.GetAtAsync($"{Tools}/vat-calculator/rates");

        var countries = (await current.DataAsync()).GetProperty("countries");
        Assert.Equal([8.1m, 3.8m, 2.6m, 0m], Rates(countries, "CH"));
        Assert.Equal([22m, 10m, 5m, 4m, 0m], Rates(countries, "IT"));
        Assert.Equal([7.7m, 3.7m, 2.5m, 0m], Rates((await past.DataAsync()).GetProperty("countries"), "CH"));
        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
    }

    /// <summary>The four calculations answer a member and refuse invalid input and anonymous callers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Calculations_AreAvailableToMembers()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsCalculate");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient();
        var vatBody = new { country = "CH", mode = "gross", cash_rounding = false, rows = new[] { new { amount = 108.1m, rate = 8.1m } } };

        using var vat = await member.PostJsonAsync($"{Tools}/vat-calculator/calculate", vatBody);
        using var margin = await member.PostJsonAsync($"{Tools}/margin-calculator/calculate", new { country = "IT", vat_rate = 22, cost = 60, mode = "margin", value = 40 });
        using var hours = await member.PostJsonAsync($"{Tools}/working-hours/calculate", new { period = "week", anchor = "2026-03-02", days = new[] { new { date = "2026-03-02", start = "08:00", end = "08:00", pause_minutes = 0 } } });
        using var telework = await member.PostJsonAsync($"{Tools}/telework/calculate", new { year = 2026 });
        using var badMargin = await member.PostJsonAsync($"{Tools}/margin-calculator/calculate", new { country = "CH", vat_rate = 8.1, cost = 1, mode = "margin", value = 100 });
        using var badHours = await member.PostJsonAsync($"{Tools}/working-hours/calculate", new { period = "week" });
        using var badTelework = await member.PostJsonAsync($"{Tools}/telework/calculate", new { year = 2000 });
        using var unsigned = await anonymous.GetAsync(new Uri($"{Tools}/vat-calculator/rates", UriKind.Relative));

        Assert.Equal(100m, (await vat.DataAsync()).GetProperty("subtotal").GetDecimal());
        var sale = await margin.DataAsync();
        Assert.Equal("EUR", sale.GetProperty("currency").GetString());
        Assert.Equal(100m, sale.GetProperty("list").GetProperty("price").GetDecimal());
        var week = await hours.DataAsync();
        Assert.Equal(0, week.GetProperty("total_minutes").GetInt32());
        Assert.Equal("same_time", week.GetProperty("days")[0].GetProperty("status").GetString());
        var year = await telework.DataAsync();
        Assert.Equal(25m, year.GetProperty("rules").GetProperty("tax_limit_percent").GetDecimal());
        Assert.Equal("ok", year.GetProperty("totals").GetProperty("level").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMargin.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badHours.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTelework.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }

    /// <summary>The timesheet and the telework summary print as PDF; an empty timesheet is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Calculations_ArePrinted()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsPrint");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var timesheet = new
        {
            period = "week",
            anchor = "2026-03-02",
            name = "Anna Rossi",
            employer = "Example SA",
            contract_weekly_hours = 40,
            hourly_rate = 25,
            days = new[] { new { date = "2026-03-02", start = "08:00", end = "17:00", pause_minutes = 60 } },
        };

        using var hours = await member.PostJsonAsync($"{Tools}/working-hours/pdf", timesheet);
        using var empty = await member.PostJsonAsync($"{Tools}/working-hours/pdf", new { period = "week", anchor = "2026-03-02" });
        using var telework = await member.PostJsonAsync($"{Tools}/telework/pdf", new { year = 2026, name = "Anna Rossi", employer = "Example SA", days = new[] { new { date = "2026-03-02", kind = "home" }, new { date = "2026-03-03", kind = "half" } } });

        foreach (var response in new[] { hours, telework })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
            var bytes = await response.Content.ReadAsByteArrayAsync();
            Assert.Equal("%PDF"u8.ToArray(), bytes[..4]);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
    }

    private static List<decimal> Rates(JsonElement countries, string country)
    {
        var entry = countries.EnumerateArray()
            .Single(c => string.Equals(c.GetProperty("country").GetString(), country, StringComparison.Ordinal));
        return [.. entry.GetProperty("rates").EnumerateArray().Select(r => r.GetDecimal())];
    }
}
