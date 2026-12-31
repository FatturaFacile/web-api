// <copyright file="CustomsDossierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Dossiers and shipment requests of customs, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsDossierTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Dossiers = CustomsTestSupport.Root + "/dossiers";
    private const string Requests = CustomsTestSupport.Root + "/shipment-requests";

    /// <summary>A dossier is opened, changed, listed, charged, delivered, documented and billed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossier_FollowsItsLifeCycle()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsDossier");

        // The dossiers are kept in Swiss francs: so are the books, which then need no exchange rate to bill them
        await factory.UseAccountingCurrencyAsync(world.Tenant, "CHF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await client.EnsureFiscalYearAsync(2026);
        _ = await client.EnsureFiscalPeriodAsync(year.GetProperty("id").GetString()!, 2026, 3);
        var id = await OpenAsync(client, world.Customer);
        var one = $"{Dossiers}/{id}";

        using var updated = await client.PutJsonAsync(one, new { status = "in_transit", notes = "Truck 12" });
        using var listed = await client.GetAtAsync($"{Dossiers}?status=in_transit&customer_contact_id={world.Customer}");
        using var revenue = await client.PostJsonAsync(one + "/charges", new { kind = "revenue", category = "freight", description = "Transport", amount = 1000, tax_rate = 8.1 });
        using var cost = await client.PostJsonAsync(one + "/charges", new { kind = "cost", category = "freight", description = "Carrier", amount = 600 });
        using var profit = await client.GetAtAsync(one + "/profitability");
        using var check = await client.GetAtAsync(one + "/assessment-check");
        using var imported = await client.PostAtAsync(one + "/import-assessments");
        using var tooMany = await client.PostJsonAsync(one + "/deliveries", new { packages = 9 });
        using var delivered = await client.PostJsonAsync(one + "/deliveries", new { packages = 4, delivered_on = "2026-03-01", recipient = "Rossi" });
        using var uploaded = await client.PostAsync(new Uri(one + "/documents", UriKind.Relative), Upload("note.pdf", "email"));
        using var refused = await client.PostAsync(new Uri(one + "/documents", UriKind.Relative), Upload("virus.exe", "email"));
        using var invoiced = await client.PostJsonAsync(one + "/invoice", new { date = "2026-03-02" });
        using var again = await client.PostJsonAsync(one + "/invoice", new { date = "2026-03-02" });
        using var shown = await client.GetAtAsync(one);
        var today = DateTime.UtcNow;
        using var summary = await client.GetAtAsync(string.Create(CultureInfo.InvariantCulture, $"{Dossiers}/monthly-summary?contact_id={world.Customer}&year={today.Year}&month={today.Month}"));

        Assert.Equal("in_transit", (await updated.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, revenue.StatusCode);
        Assert.Equal(HttpStatusCode.Created, cost.StatusCode);
        Assert.Equal(400, (await profit.DataAsync()).GetProperty("result").GetDecimal());
        Assert.True((await check.DataAsync()).GetProperty("matches").GetBoolean());
        Assert.Equal(0, (await imported.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.Created, delivered.StatusCode);
        Assert.Equal("note.pdf", (await uploaded.DataAsync(HttpStatusCode.Created)).GetProperty("file_name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Created, invoiced.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var data = await shown.DataAsync();
        Assert.Equal("invoiced", data.GetProperty("status").GetString());
        Assert.Equal(2, data.GetProperty("charges").GetArrayLength());
        Assert.Equal(1, data.GetProperty("documents").GetArrayLength());
        Assert.Equal(1, data.GetProperty("deliveries").GetArrayLength());
        Assert.Equal(1000, (await summary.DataAsync()).GetProperty("revenue_total").GetDecimal());
    }

    /// <summary>Wrong bodies, unknown records and members without the right are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossier_Routes_AreGuarded()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsDossierGuard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, readerEmail) = await factory.AddMemberAsync(world.Tenant, "CustomsDossierReader", TenantRoles.Member, "customs.read");
        using var reader = await factory.CreateBearerClientAsync(readerEmail);
        var id = await OpenAsync(client, world.Customer);
        var unknown = $"{Dossiers}/{Guid.NewGuid()}";
        var today = DateTime.UtcNow;

        using var empty = await client.PostJsonAsync(Dossiers, new { status = "open" });
        using var foreignCustomer = await client.PostJsonAsync(Dossiers, Body(Guid.NewGuid()));
        using var missing = await client.GetAtAsync(unknown);
        using var charge = await client.PostJsonAsync(unknown + "/charges", new { kind = "cost", category = "other", description = "x", amount = 1 });
        using var badSummary = await client.GetAtAsync($"{Dossiers}/monthly-summary");
        using var hidden = await reader.GetAtAsync($"{Dossiers}/{id}/profitability");
        using var summary = await reader.GetAtAsync(string.Create(CultureInfo.InvariantCulture, $"{Dossiers}/monthly-summary?contact_id={world.Customer}&year={today.Year}&month={today.Month}"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, charge.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSummary.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, hidden.StatusCode);
        Assert.False((await summary.DataAsync()).GetProperty("dossiers")[0].TryGetProperty("result", out _));
    }

    /// <summary>A pending request is answered once: accepting opens a dossier.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ShipmentRequests_AreAnsweredOnce()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsShipment");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await SeedRequestAsync(world);
        var second = await SeedRequestAsync(world);

        using var listed = await client.GetAtAsync(Requests + "?status=pending");
        using var invalid = await client.PostJsonAsync($"{Requests}/{first}/accept", new { currency = "FR" });
        using var accepted = await client.PostJsonAsync($"{Requests}/{first}/accept", new { currency = "CHF" });
        using var twice = await client.PostJsonAsync($"{Requests}/{first}/accept", new { currency = "CHF" });
        using var refused = await client.PostAtAsync($"{Requests}/{second}/refuse");
        using var refusedTwice = await client.PostAtAsync($"{Requests}/{second}/refuse");
        using var unknown = await client.PostAtAsync($"{Requests}/{Guid.NewGuid()}/refuse");

        Assert.Equal(2, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("open", (await accepted.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal("refused", (await refused.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refusedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private static object Body(Guid customer) => new
    {
        customer_contact_id = customer,
        service_type = "forwarding",
        direction = "import",
        currency = "CHF",
        packages = 4,
        gross_weight_kg = 120.5,
    };

    private static MultipartFormDataContent Upload(string name, string kind)
    {
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes("content"));
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return new MultipartFormDataContent { { file, "file", name }, { new StringContent(kind), "document_kind" } };
    }

    private static async Task<Guid> OpenAsync(HttpClient client, Guid customer)
    {
        using var created = await client.PostJsonAsync(Dossiers, Body(customer));
        return CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
    }

    private async Task<Guid> SeedRequestAsync(SdiWorld world)
    {
        var request = new CustomsShipmentRequest
        {
            ContactId = world.Customer,
            ServiceType = "forwarding",
            Direction = "export",
            OriginCountry = "CH",
            DestinationCountry = "IT",
            GrossWeightKg = 10m,
            Packages = 1,
        };
        request.AssignTenant(world.Tenant);
        return await factory.InGlobalScopeAsync(async context =>
        {
            _ = context.Add(request);
            _ = await context.SaveChangesAsync();
            return request.Id;
        });
    }
}
