// <copyright file="ToolPayrollTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Net salary and employer cost over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ToolPayrollTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Tools = "/api/v1/tools";

    /// <summary>Members calculate and print; invalid input and anonymous callers are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Estimates_AreAvailableToMembers()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsPayroll");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient();
        var body = new { year = 2026, amount = 6500, period = "month", salaries_per_year = 13, birth_year = 1991, situation = "resident", canton = "TI", nbu_rate_percent = 1.2 };

        using var net = await member.PostJsonAsync($"{Tools}/net-salary/calculate", body);
        using var cost = await member.PostJsonAsync($"{Tools}/employer-cost/calculate", body);
        using var netPdf = await member.PostJsonAsync($"{Tools}/net-salary/pdf", body);
        using var costPdf = await member.PostJsonAsync($"{Tools}/employer-cost/pdf", body);
        using var bad = await member.PostJsonAsync($"{Tools}/net-salary/calculate", new { year = 2026 });
        using var badCost = await member.PostJsonAsync($"{Tools}/employer-cost/calculate", new { year = 2026 });
        using var unsigned = await anonymous.GetAsync(new Uri($"{Tools}/net-salary/tariffs?year=2026", UriKind.Relative));

        Assert.Equal(5764.15m, (await net.DataAsync()).GetProperty("net").GetProperty("month").GetDecimal());
        Assert.Equal(75176m, (await cost.DataAsync()).GetProperty("employee_net").GetProperty("year").GetDecimal());
        foreach (var response in new[] { netPdf, costPdf })
        {
            Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
            var bytes = await response.Content.ReadAsByteArrayAsync();
            Assert.Equal("%PDF"u8.ToArray(), bytes[..4]);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCost.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }

    /// <summary>A tariff imported through the payroll module is used by the tool of the same company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ImportedTariff_IsUsed()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsTariff");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var record = string.Create(CultureInfo.InvariantCulture, $"0601TI{"A0N",-10}20260101{0:D9}{10000:D9}   {0:D9}{1000:D5}");
        using var form = new MultipartFormDataContent { { new StringContent(record), "content" } };

        using var imported = await owner.PostAsync(new Uri("/api/v1/payroll/withholding-tax-tariffs/import", UriKind.Relative), form);
        using var tariffs = await owner.GetAtAsync($"{Tools}/net-salary/tariffs?year=2026");
        using var net = await owner.PostJsonAsync(
            $"{Tools}/net-salary/calculate",
            new { year = 2026, amount = 6500, period = "month", salaries_per_year = 13, birth_year = 1991, situation = "source", canton = "TI" });

        Assert.Equal(HttpStatusCode.OK, imported.StatusCode);
        Assert.Equal("TI", (await tariffs.DataAsync())[0].GetProperty("canton").GetString());
        var source = (await net.DataAsync()).GetProperty("source");
        Assert.Equal("A0N", source.GetProperty("tariff_code").GetString());
        Assert.Equal(10m, source.GetProperty("rate_percent").GetDecimal());
    }
}
