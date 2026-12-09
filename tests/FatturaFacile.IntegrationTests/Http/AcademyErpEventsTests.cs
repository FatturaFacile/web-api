// <copyright file="AcademyErpEventsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// End-to-end tests of the ERP events the business flows offer to the Academy: the missions of a sandbox tenant complete
/// when the matching business operation is made over HTTP, and a production tenant is left alone.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class AcademyErpEventsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AcademyTestSupport.Root;

    [Fact]
    public async Task CreatingAnInvoice_CompletesTheDraftAndThePostMissions()
    {
        var world = await SeedSandboxAsync("AcademyEventInvoice");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await StartAsync(owner, "it-draft-invoice", "it-post-invoice", "it-close-vat-period");

        _ = await owner.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer));

        Assert.Equal("completed", await StatusAsync(owner, "it-draft-invoice"));
        Assert.Equal("completed", await StatusAsync(owner, "it-post-invoice"));
        Assert.Equal("started", await StatusAsync(owner, "it-close-vat-period"));
    }

    [Fact]
    public async Task CreatingAndApprovingASalesOrder_CompletesTheOrderMissions()
    {
        var world = await SeedSandboxAsync("AcademyEventOrder");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await StartAsync(owner, "dev-create-sales-order", "dev-approve-sales-order");

        var order = await owner.CreateOrderInCurrencyAsync(world.Customer, "EUR");

        Assert.Equal("completed", await StatusAsync(owner, "dev-create-sales-order"));
        Assert.Equal("started", await StatusAsync(owner, "dev-approve-sales-order"));

        using var approved = await owner.PostAsJsonAsync($"{InvoicingTestSupport.OrdersRoot}/{order.Id()}/approve", new { });

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("completed", await StatusAsync(owner, "dev-approve-sales-order"));
    }

    [Fact]
    public async Task ABusinessOperationOfAProductionTenant_IsNotAffectedByTheAcademy()
    {
        var world = await factory.SeedSdiWorldAsync("AcademyEventProduction");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var invoice = await owner.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer));

        Assert.Equal("posted", invoice.GetProperty("status").GetString());
    }

    private static async Task<JsonElement> TracksAsync(HttpClient client)
    {
        using var response = await client.GetAtAsync(Root + "/tracks");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<string> StatusAsync(HttpClient client, string code)
    {
        foreach (var track in (await TracksAsync(client)).EnumerateArray())
        {
            foreach (var mission in track.GetProperty("missions").EnumerateArray())
            {
                if (string.Equals(mission.GetProperty("code").GetString(), code, StringComparison.Ordinal))
                {
                    return mission.GetProperty("status").GetString()!;
                }
            }
        }

        throw new InvalidOperationException("Unknown mission " + code);
    }

    private static async Task StartAsync(HttpClient client, params string[] codes)
    {
        foreach (var code in codes)
        {
            string? id = null;
            foreach (var track in (await TracksAsync(client)).EnumerateArray())
            {
                foreach (var mission in track.GetProperty("missions").EnumerateArray())
                {
                    if (string.Equals(mission.GetProperty("code").GetString(), code, StringComparison.Ordinal))
                    {
                        id = mission.GetProperty("id").GetString();
                    }
                }
            }

            using var started = await client.PostIdempotentAsync($"{Root}/missions/{id}/start", new { }, "start-" + code + "-" + Guid.NewGuid());
            Assert.Equal(HttpStatusCode.Created, started.StatusCode);
        }
    }

    private async Task<SdiWorld> SeedSandboxAsync(string label)
    {
        var world = await factory.SeedSdiWorldAsync(label);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await context.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.MergeSettings(new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["sandbox"] = JsonSerializer.SerializeToElement(true) });
            await context.SaveChangesAsync();
            return true;
        });
        return world;
    }
}
