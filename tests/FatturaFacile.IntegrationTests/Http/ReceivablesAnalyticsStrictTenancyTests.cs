// <copyright file="ReceivablesAnalyticsStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesAnalyticsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesAnalyticsStrictTenancyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task AnotherTenant_SeesNoReceivables()
    {
        using var first = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaTenantA");
        var world = await factory.SeedInvoicingWorldAsync("RaTenantB");
        using var other = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var aging = await other.GetDataAsync($"{Root}/aging");
        var dashboard = await other.GetDataAsync($"{Root}/dashboard");
        var dso = await other.GetDataAsync($"{Root}/dso");
        var report = await other.GetDataAsync($"{ReportsRoot}/receivables-aging");
        var register = await other.GetDataAsync($"{ReportsRoot}/sales-register?from={Days(-200)}&to={Days(1)}");

        Assert.Equal((0m, 0), (aging.GetProperty("total_open").AsDecimal(), aging.GetProperty("customers").GetArrayLength()));
        Assert.Equal(("0.00", 0), (dashboard.GetProperty("kpis").GetProperty("total_open").GetString(), dashboard.GetProperty("blocked").GetArrayLength()));
        Assert.Equal((0m, 0m), (dso.GetProperty("receivables").AsDecimal(), dso.GetProperty("credit_sales").AsDecimal()));
        Assert.Equal(0, report.GetProperty("customers").GetArrayLength());
        Assert.Equal(0, register.GetProperty("documents").GetArrayLength());
        Assert.NotEqual(first.World.Tenant, world.Tenant);
    }

    [Fact]
    public async Task AnotherTenant_CannotUseTheCustomersOfTheFirst()
    {
        using var first = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaTenantCustomerA");
        var world = await factory.SeedInvoicingWorldAsync("RaTenantCustomerB");
        using var other = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var path in new[]
        {
            $"{Root}/aging?customer_id={first.Acme}",
            $"{Root}/dso?customer_id={first.Acme}",
            $"{Root}/provision?customer_id={first.Acme}",
            $"{ReportsRoot}/receivables-aging?customer_id={first.Acme}",
        })
        {
            using var response = await other.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("customer_id"));
        }
    }

    [Fact]
    public async Task TheProvisionRatesAndPostingsBelongToTheTenant()
    {
        using var first = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaTenantProvisionA");
        var world = await factory.SeedInvoicingWorldAsync("RaTenantProvisionB");
        using var other = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await first.Client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["31_60"] = 10 } });
        using var posted = await first.Client.PostAsJsonAsync($"{Root}/provision/post", new { });

        var foreignProvision = await other.GetDataAsync($"{Root}/provision");
        var foreignPostings = await other.GetDataAsync($"{Root}/provision/postings");
        using var foreignPost = await other.PostAsJsonAsync($"{Root}/provision/post", new { });
        using var foreignSave = await other.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["current"] = 3 } });
        var ownProvision = await first.Client.GetDataAsync($"{Root}/provision");
        var ownPostings = await first.Client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        Assert.All(foreignProvision.GetProperty("lines").EnumerateArray(), l => Assert.True(l.GetProperty("is_default_rate").GetBoolean()));
        Assert.Equal(0, foreignPostings.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, foreignPost.StatusCode);
        Assert.False((await foreignPost.ReadJsonAsync()).GetProperty("data").GetProperty("posted").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, foreignSave.StatusCode);
        var line = ownProvision.GetProperty("lines").EnumerateArray().Single(l => string.Equals(l.GetProperty("key").GetString(), "current", StringComparison.Ordinal));
        Assert.True(line.GetProperty("is_default_rate").GetBoolean());
        Assert.Equal("43.31", ownProvision.GetProperty("total_provision").GetString());
        Assert.Equal(1, ownPostings.GetArrayLength());
    }
}
